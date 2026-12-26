import json
import re
import sys
from pathlib import Path

root = Path(__file__).resolve().parent.parent
scripts = root / 'Assets/Ilhado/Scripts'
target = scripts / 'Secrets/SecretPapersArchive.cs'
models = ('folha', 'bilhete', 'caderno', 'carta', 'pasta', 'prancheta', 'etiqueta', 'contrato')
usual = {'Notice': 'folha', 'Diary': 'caderno', 'Letter': 'carta', 'Report': 'pasta', 'Note': 'bilhete', 'Memo': 'folha', 'Chart': 'prancheta', 'Minutes': 'pasta', 'Label': 'etiqueta', 'Log': 'prancheta', 'Inventory': 'caderno', 'Contract': 'contrato', 'Bulletin': 'folha', 'Card': 'folha', 'Transcript': 'folha'}
maps = {'ilha': 'Island', 'tundra': 'Tundra', 'deserto': 'Desert', 'abismo': 'Cavern'}
budget = {'Note': 170, 'Label': 200, 'Card': 260, 'Notice': 460}
fixed = ('abismo_solto', 'abismo_azul', 'abismo_amarelo', 'abismo_vermelho')
places = json.loads((root / 'Modelagem/HISTORIA_lugares.json').read_text(encoding='utf-8'))
backMark = '\n\n(No verso, a lápis)\n'
bases = {'á': 'a', 'à': 'a', 'â': 'a', 'ã': 'a', 'ä': 'a', 'é': 'e', 'è': 'e', 'ê': 'e', 'í': 'ı', 'ì': 'ı', 'î': 'ı', 'ï': 'ı', 'ó': 'o', 'ò': 'o', 'ô': 'o', 'õ': 'o', 'ö': 'o', 'ú': 'u', 'ù': 'u', 'û': 'u', 'ü': 'u', 'ç': 'c', 'ñ': 'n', 'i': 'ı', 'j': 'j'}


def enum(path, name):
    body = re.search(r'enum ' + name + r'\b[^{]*\{([^}]*)\}', (scripts / path).read_text(encoding='utf-8')).group(1)
    return [part.split('=')[0].strip() for part in body.split(',') if part.strip()]


def alphabets():
    text = (scripts / 'UI/PenGlyphs.cs').read_text(encoding='utf-8')
    found = []
    for name in ('hand', 'typed'):
        body = re.search(r'const string ' + name + r' = @"(.*?)\n";', text, re.S).group(1)
        found.append({line.replace('""', '"')[0] for line in body.strip('\n').split('\n') if line})
    return found[0] & found[1] if len(found[1]) > 60 else found[0]


def missing(text, letters):
    lost = set()
    for letter in text:
        base = bases.get(letter.lower(), letter)
        if letter.isupper() and letter.lower() in bases: base = bases[letter.lower()].replace('ı', 'i').upper()
        if letter not in ' \n' and base not in letters and letter not in letters: lost.add(letter)
    return lost


def signed(entry):
    if 'signature' in entry: return 1 if entry['signature'] else 0
    if entry['style'] not in ('Notice', 'Diary', 'Letter', 'Note', 'Chart', 'Log'): return 0
    last = entry['text'].split('\n')[-1]
    return 1 if '\n' in entry['text'] and len(last) <= 32 and not re.search(r'[\d:_!?]|\.$', last) else 0


def quoted(text): return 'null' if text is None else '"' + text.replace('\\', '\\\\').replace('"', '\\"').replace('\n', '\\n') + '"'


def listed(kind, values): return 'new[] { ' + ', '.join(quoted(v) if kind is None else kind + '.' + v for v in values) + ' }'


def rule(place):
    if not place: return 'null'
    parts = ['maps = ' + listed('Biome', [maps[m] for m in place['maps']])]
    if place.get('kinds'): parts.append('kinds = ' + listed('PoiKind', place['kinds']))
    if place.get('tags'): parts.append('tags = ' + listed('LootTag', place['tags']))
    if place.get('sites'): parts.append('sites = ' + listed(None, place['sites']))
    if place.get('zone'): parts.append('zone = true')
    if place.get('chance', 1) < 1: parts.append(f"chance = {place['chance']:g}f")
    return 'new PaperPlace { ' + ', '.join(parts) + ' }'


def check(entries, banned):
    errors, notes, seen = [], [], set(re.findall(r'Paper\("([a-z_0-9]+)"', (scripts / 'Secrets/SecretPapers.cs').read_text(encoding='utf-8'))) | {'cidade_boletim', 'ultimo'}
    styles, kinds, tags, letters = enum('Secrets/SecretPapers.cs', 'PaperStyle'), enum('World/WorldTypes.cs', 'PoiKind'), enum('World/PoiContracts.cs', 'LootTag'), alphabets()
    for entry in entries:
        name = entry.get('id', '?')
        def bad(text): errors.append(f'{name}: {text}')
        lack = [key for key in ('id', 'style', 'title', 'text') if not entry.get(key)]
        if lack:
            bad('falta ' + ', '.join(lack))
            continue
        entry['text'] = entry['text'].replace('\r\n', '\n').strip('\n')
        if ' / ' in entry['style']: entry['style'], entry['model'] = [part.strip() for part in entry['style'].split('/')]
        if not isinstance(entry.get('place'), dict): entry['place'] = places.get(name)
        style, text = entry['style'], entry['text']
        if not re.fullmatch(r'[a-z0-9_]+', name): bad('id só com minúsculas, números e _')
        if name in seen: bad('id repetido')
        seen.add(name)
        if style not in styles:
            bad('estilo desconhecido ' + style)
            continue
        entry.setdefault('model', usual[style])
        if entry['model'] not in models: bad('modelo desconhecido ' + entry['model'])
        whole = entry['title'] + '\n' + text + '\n' + (entry.get('house') or '')
        lost = missing(whole, letters)
        if lost: bad('letras que o jogo não desenha: ' + ' '.join(sorted(lost)))
        if '\u2014' in whole or '\u2013' in whole: bad('travessão')
        if '>' in whole: bad('o sinal > é reservado')
        for word in banned:
            if re.search(r'\b' + re.escape(word) + r'\b', whole, re.I): bad('palavra vetada: ' + word)
        if style in ('Notice', 'Card') and '\n\n' not in text: bad('precisa de cabeçalho e linha em branco')
        if style == 'Contract' and backMark not in text: bad('precisa do verso')
        if style == 'Transcript' and text.count('\n\n') != 2: bad('precisa de três blocos: ficha, inscrição e anotação')
        most = budget.get(style, 520)
        if len(text) > most: notes.append(f'{name}: {len(text)} letras, passa de {most}, confira a foto')
        if len(entry['title']) > 60: notes.append(f"{name}: título longo ({len(entry['title'])})")
        place = entry.get('place')
        if name in fixed:
            if place: bad('é papel fixo da zona, place deve ser null')
            continue
        if not place:
            notes.append(name + ': sem lugar, só aparece se um modelo tiver o marcador')
            continue
        if not isinstance(place, dict) or not place.get('maps'):
            bad('place precisa de maps')
            continue
        for key, known in (('maps', maps), ('kinds', kinds), ('tags', tags)):
            for value in place.get(key) or []:
                if value not in known: bad(f'{key} desconhecido: {value}')
        if not 0 < place.get('chance', 1) <= 1: bad('chance entre 0 e 1')
        extra = set(place) - {'maps', 'kinds', 'tags', 'sites', 'zone', 'chance'}
        if extra: bad('campo desconhecido em place: ' + ', '.join(sorted(extra)))
    for name in fixed:
        if name not in seen: notes.append(name + ': falta o texto deste papel fixo')
    return errors, notes


def write(entries):
    lines = ['using System;', '', 'namespace Ilhado', '{', '    public static partial class SecretPapers', '    {']
    if entries:
        lines += ['        static PaperInfo[] archive => new[]', '        {']
        rows = [f"            Entry({quoted(e['id'])}, PaperStyle.{e['style']}, {quoted(e['model'])}, {quoted(e.get('house') or None)}, {signed(e)}, {quoted(e['title'])}, {quoted(e['text'])}, {rule(e.get('place'))})" for e in entries]
        lines += [row + ',' for row in rows[:-1]] + [rows[-1], '        };']
    else: lines.append('        static PaperInfo[] archive => Array.Empty<PaperInfo>();')
    target.write_text('\n'.join(lines + ['    }', '}', '']), encoding='utf-8', newline='\n')


if __name__ == '__main__':
    sys.stdout.reconfigure(encoding='utf-8')
    entries, banned = [], []
    for name in sys.argv[1:]:
        text = Path(name).read_text(encoding='utf-8-sig')
        if name.endswith('.json'):
            source = json.loads(text)
            entries += source if isinstance(source, list) else source.get('papers') or source.get('documentos') or []
        else: banned += [w.strip() for w in text.splitlines() if w.strip()]
    errors, notes = check(entries, banned)
    for note in notes: print('AVISO', note)
    for error in errors: print('ERRO', error)
    if errors: sys.exit(1)
    write(entries)
    print(f'{len(entries)} documentos em {target.name}')
