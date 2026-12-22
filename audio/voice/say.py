"""How a line on screen should be read out, and a fair way to compare it with what a speech recogniser heard."""
import re
ONES = 'zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen'.split(); TENS = 'x x twenty thirty forty fifty sixty seventy eighty ninety'.split()
def num(n):
    if n < 20: return ONES[n]
    if n < 100: return TENS[n // 10] + ('-' + ONES[n % 10] if n % 10 else '')
    if n < 1000: return ONES[n // 100] + ' hundred' + (' and ' + num(n % 100) if n % 100 else '')
    return num(n // 1000) + ' thousand' + (' ' + num(n % 1000) if n % 1000 else '')
year = lambda n: num(n // 100) + ' ' + num(n % 100)
FIX = [('Psst. ', 'Hey. '), ('80CANDLES', 'eighty candles'), ('80MATCHES', 'eighty matches'), ('CAKEKNIFE', 'cake knife'), ('PARTYHATS', 'party hats'), ('TEATOWELS', 'tea towels'), ('BIGSPOONS', 'big spoons'), ('NICEPLATE', 'nice plate'), ('CAKEFORKS', 'cake forks'), ('PAPERHATS', 'paper hats'), ('MILKBREAD', 'milk bread'),
       ('27-B', 'twenty-seven B'), ('60-M', 'sixty M'), ('6d.', 'sixpence.'), ('HMS', 'H.M.S.'), ('Grade II', 'Grade Two'), ('Dr. ', 'Doctor '), ('Ms. ', 'Miss '), ('*Thever adain.*', 'Thever a-dane.'), ('Déjà Vu', 'déjà vu'), ('doorn— ', 'doorn... '), ('(from the kitchen, very faintly)', '')]
def speak(t):
    for a, b in FIX: t = t.replace(a, b)
    t = re.sub(r'£(\d+)', lambda m: num(int(m[1])) + (' pounds' if m[1] != '1' else ' pound'), t); t = re.sub(r'\b(1[89]\d\d)\b', lambda m: year(int(m[1])), t); t = re.sub(r'\d+', lambda m: num(int(m[0])), t)
    t = re.sub(r"\b[A-Z][A-Z']+(?![\w.])|\b[A-Z][A-Z']+(?=\.(?!\w))", lambda m: m[0].lower(), t)   # shouted on screen, but not spelled out loud
    t = re.sub(r'[*“”]', '', t).replace('’', "'").replace('\n', ' '); t = re.sub(r"(?<!\w)'|'(?!\w)", '', t) if t.count("'") % 2 == 0 and re.search(r"(?<!\w)'\w", t) else t
    t = re.sub(r'^\s*\.\.\.\s*', '', t); t = re.sub(r'\.\.\.', '…', t); t = re.sub(r'\s+', ' ', t).strip(); return re.sub(r'(^|[.!?…:] )([a-z])', lambda m: m[1] + m[2].upper(), t)
SAME = {'doctor': 'dr', 'ms': 'miss', 'handle': 'handel', 'okay': 'ok', 'grey': 'gray', 'colour': 'color', 'favour': 'favor', 'honour': 'honor', 'oclock': 'o clock', 'ohh': 'oh', 'ohhh': 'oh', 'ahh': 'ah', 'brr': 'burr', 'mum': 'mom', 'doorknob': 'door knob', 'biscuits': 'biscuit'}
def words(t):
    t = re.sub(r'\b909\b', 'nine oh nine', t.lower().replace('’', "'")).replace('h.m.s.', 'hms'); t = re.sub(r'£(\d+)', r'\1 pounds', t); t = re.sub(r'\b(1[89]\d\d)\b', lambda m: year(int(m[1])), t); t = re.sub(r'\d+', lambda m: num(int(m[0])), t); t = re.sub(r'[-—…]', ' ', t); t = re.sub(r"[^a-z' ]|(?<!\w)'|'(?!\w)", '', t)
    return ' '.join(SAME.get(w.replace("'", ''), w) for w in t.split())
def error(want, got):
    """character error rate on the squashed words, so 'door knob' and 'doorknob' agree"""
    a, b = words(want).replace(' ', ''), words(got).replace(' ', ''); p = list(range(len(b) + 1))
    for i, x in enumerate(a, 1):
        q = [i]
        for j, y in enumerate(b, 1): q.append(min(p[j] + 1, q[-1] + 1, p[j - 1] + (x != y)))
        p = q
    return p[-1] / max(1, len(a))
if __name__ == '__main__':
    import json, os; [print(l['who'], '|', speak(l['text'])) for l in json.load(open(os.path.dirname(os.path.abspath(__file__)) + '/../../dist/voice/lines.json')) if speak(l['text']) != l['text']]
