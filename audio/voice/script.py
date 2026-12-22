"""script.py: every line anybody in the game can say, read out of the C# source.  python3 script.py -> dist/voice/lines.json"""
import glob, json, os, re, sys
H = os.path.dirname(os.path.abspath(__file__)); R = f'{H}/../..'; SRC = f'{R}/game/Assets/Scripts'
NUM = 'zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty'.split(); cap = lambda s: s[0].upper() + s[1:]; DAY = 'Monday Tuesday Wednesday Thursday Friday'.split()

def key(who, text):
    h = 2166136261
    for b in f'{who}:{text}'.encode(): h = (h ^ b) * 16777619 & 0xffffffff
    return f'{h:08x}'

def skip(s, i):
    """index just past the string literal starting at s[i] (the quote)"""
    holes = i > 0 and s[i - 1] == '$'; i += 1
    while s[i] != '"':
        if s[i] == '\\': i += 2; continue
        if holes and s[i] == '{': i = close(s, i); continue
        i += 1
    return i + 1
def close(s, i):
    d = 0
    while True:
        c = s[i]
        if c == '"': i = skip(s, i); continue
        if c == "'": i = s.index("'", i + (3 if s[i + 1] == '\\' else 2)) + 1; continue
        if c in '([{': d += 1
        if c in ')]}':
            d -= 1
            if d == 0: return i + 1
        i += 1
def args(s):
    """split 'a, b, c' at the top level"""
    out, i, a = [], 0, 0
    while i < len(s):
        if s[i] == '"': i = skip(s, i); continue
        if s[i] == "'": i = s.index("'", i + (3 if s[i + 1] == '\\' else 2)) + 1; continue
        if s[i] in '([{': i = close(s, i); continue
        if s[i] == ',': out.append(s[a:i].strip()); a = i + 1
        i += 1
    return out + [s[a:].strip()]
NOT = re.compile(r'(Has|Owns|Use|Fire|Badge|Play|Give|Count|Find|Add|AddDoc|On|new\[\] \{[^"]*)\($|(==|!=) *$|\[\d*$')
def literals(e):
    """string literals in an expression that are things said, not flags or comparisons"""
    i = 0; out = []
    while i < len(e):
        if e[i] == "'": i = e.index("'", i + (3 if e[i + 1] == '\\' else 2)) + 1; continue
        if e[i] != '"': i += 1; continue
        j = skip(e, i); d = e[i - 1] == '$' if i else False; before = e[:i - d].rstrip(' '); t = e[i + 1:j - 1].replace('\\n', '\n').replace('\\"', '"')
        if not NOT.search(before): out.append((d, t, before.endswith('+') or e[j:].lstrip().startswith('+ ')))
        i = j
    return out

said, dyn = {}, []
def add(who, text): said.setdefault(key(who, text), (who, text))
def take(who, expr, where):
    for d, t, joined in literals(expr):
        if d and '{' in t or joined: dyn.append((who, t, where))
        elif re.search(r'\s|[.!?…]$', t): add(who, t)
for f in sorted(glob.glob(f'{SRC}/*/*.cs')):
    b = os.path.basename(f)[:-3]
    if b in ('Bot', 'HudDemo', 'Voice'): continue
    s = open(f).read()
    for m in re.finditer(r'(?<![\w.])(Handel|Placed|Say|Look|Look2|Item|ExitDoor|You)\(|(blocked) = |string\[\]\[?\]? (bl|pl|cn2|kl|q|fz) = ', s):
        fn = m[1] or m[2] or m[3]; w = f'{b}:{s.count(chr(10), 0, m.start()) + 1}'
        if m[1]:
            a = args(s[m.end():close(s, m.end() - 1) - 1])
            if '"' not in ''.join(a) or a[0].startswith('string '): continue
            if fn in ('Handel', 'Placed', 'You'): [take({'Handel': 'handel', 'Placed': 'placed', 'You': 'you'}[fn], x, w) for x in a]
            elif fn == 'Say': who = ['tibia', 'humphrey', 'patella'] if 'SK[' in a[0] else [a[0].strip('"')]; [take(x, y, w) for x in who for y in a[1:]]
            elif fn == 'Look': [take('handel', x, w) for x in a[2:]]
            elif fn == 'Look2': [take('you', x, w) for x in a[2:]]
            elif fn == 'Item': take('handel', a[2], w)
            elif fn == 'ExitDoor': take('handel', a[3], w)
        elif fn == 'blocked': e = s.index(';', m.end()); e = close(s, s.index('{', m.end())) if s[m.end():].startswith('() => {') else e; take('handel', re.sub(r'Placed\(.*?\)\); ', '', s[m.end():e]), w)
        else: take({'bl': 'penguin', 'pl': 'penguin', 'cn2': 'concierge', 'kl': 'you', 'q': 'handel', 'fz': 'captain'}[fn], s[m.end():close(s, s.index('{', m.end()))], w)
    for m in re.finditer(r'spoken = "', s): add('handel', s[m.end():skip(s, m.end() - 1) - 1])

# ---- lines with a puzzle's own values in them, spelled out
def src(name, pat): return re.findall(r'"(\w+)"', re.search(pat, open(f'{SRC}/Rooms/{name}.cs').read())[1])
def dynamic():
    for w in src('Room01', r'string word = [^{]*\{([^}]*)\}'): yield 'handel', f"“{w}”! And inside... leftovers. Labelled by a woman with a system. I've missed her systems."
    for n in range(2, 13): yield 'placed', f"Rejected. {cap(NUM[n])} of these answers aren't true of the form they're on."; yield 'conductor', f'{cap(NUM[n])} of those tickets are wrong. They look very hurt.'
    for m in ('September', 'October', 'November', 'December'): yield 'handel', f'Employee of the Month, {m}: Gerald. The photographer has captured every single leaf.'
    for w in src('Room03', r'string mw = [^{]*\{([^}]*)\}'): yield 'handel', f"{cap(w.lower())}! It's always {w.lower()}. There's a telegram come out."
    for d in ('Dead level.', "Left side's heavier.", "Right side's heavier."): yield 'handel', f"{d} That's both weighings. Now pick the heavy one."
    for n in range(3, 11): yield 'handel', f'{cap(NUM[n])} turns on the nose, and out rolls a marble. Slightly sticky.'
    for n in range(4, 18): yield 'handel', f"The recipe says {NUM[n]} minutes exactly. There's nothing to time it with. My watch stopped. I don't have a watch."; yield 'handel', f"{cap(NUM[n])} minutes on the dot. Three pictures, coming up out of nothing like a bad memory. They're on the line."
    for n in range(0, 41): u = 'minute' if n == 1 else 'minutes'; yield 'handel', f'Pulled it after {n} {u}.'; yield 'handel', f'That was {n} {u}.'
    yield 'handel', "It's a photograph of fog. In fog. Fresh sheet."; yield 'handel', "It's gone black. Very moody. Completely useless. Fresh sheet."
    for n in range(1, 13): s = 's' if n > 1 else ''; yield 'handel', f"Too bright, by {NUM[n]} stop{s}. It's a picture of a bear on the surface of the sun."; yield 'handel', f"Too dark, by {NUM[n]} stop{s}. It's a picture of a bear at the bottom of a well."
    for n in range(1, 12): yield 'handel', f"The first {'one was' if n == 1 else NUM[n] + ' were'} right. After that it was all lies."
    for c in ('left', 'middle', 'right'): yield 'handel', f"The {c} coffin's open. And there's nobody in it. Which is the best possible thing to be in a coffin."
    for n in range(0, 3): yield 'handel', f"Three skulls over the door, and {'none' if n == 0 else NUM[n]} of them lit. It wants the organ played, the family named, and the graves added up."
    for w in re.findall(r'\("([A-Z]+)", "', open(f'{SRC}/Rooms/Room06.cs').read()): yield 'humphrey', f"{w}! Our song! They played that at my funeral. I'd have wept, but, you know. No ducts."
    for w in src('Room07', r'fw = [^{]*\{([^}]*)\}'): yield 'handel', f"“{w}.” That's what the ship's been trying to tell us. For years, by the look of the flags. Thank you, ship."
    for w in ('PORT', 'STARBOARD', 'DIVE', 'RISE', 'AHEAD', 'ASTERN'): yield 'captain', f'{w}, then'; yield 'captain', f'then {w}, then'; yield 'captain', f'then {w}!'; yield 'captain', f'{w}!'
    for n in range(0, 6): yield 'handel', f"Six sockets, {'no' if n == 0 else NUM[n]} memories. Every job we finish down here, another one floats up. Ghastly system. We need all six."
    for al in range(1, 6):
        yield 'penguin', f'{cap(NUM[al])} of the scoops belong. Not one of them is where it belongs. I sympathise.'
        for a in range(1, 6):
            if a <= al: yield 'penguin', f"{cap(NUM[a])} in the right place. {'The rest are strangers to me.' if al == a else cap(NUM[al - a]) + ' more that I like, in the wrong place.'}"
    for i, d in enumerate(DAY):
        yield 'handel', f"The case is sealed. It's only ever opened on a Monday, when somebody comes to wind it. This is {d}."; yield 'handel', f"It's {d}. If we sow it now there'll be nothing worth having by Friday. The packet did say the *start* of the week."
        yield 'handel', f"Lay it down on {d} and by Friday it's had {'no nights' if i == 4 else 'one night' if i == 3 else NUM[4 - i] + ' nights'}. The label wants four."
    for w in src('Room09', r' words = [^{]*\{([^}]*)\}'): yield 'handel', f"“{w}.” That's what she's been spelling out all week. And there's our room key. Nine-oh-nine."
    yield 'handel', "“HEART.” She's been spelling it out all week, one thing at a time. ...And there's our room key. Nine-oh-nine. Heavier than it looks."
    n = ['something aged for the concierge', 'the bill paid', 'our key out of that suitcase']
    for k in range(1, 8): l = [n[i] for i in range(3) if k >> i & 1]; yield 'handel', f"Saturday. Check-out. They won't let us through without {', '.join(l[:-1]) + (' and ' if len(l) > 1 else '') + l[-1]}."
    for w in src('Room10', r' WORDS = [^{]*\{([^}]*)\}'): yield 'placed', f"{w}. You'd be amazed how often it's that, dear. Off you go. Quickly."
    for t in ('Put her things back where they belong first, and then see what they say.', 'See to that cake first. There was a note under it.'): yield 'placed', "Not yet, dear. I can't take a *guess*. " + t
    # Story mode's own numbers, so nothing has to be left out there
    for l in open(f'{H}/story.tsv').read().split('\n') if os.path.exists(f'{H}/story.tsv') else []:
        if l: yield tuple(l.split('\t'))
for w, t in dynamic(): add(w, t)
if __name__ == '__main__':
    out = [dict(key=k, who=w, text=t) for k, (w, t) in said.items() if re.search('[A-Za-z]', t)]; os.makedirs(f'{R}/dist/voice', exist_ok=True); json.dump(out, open(f'{R}/dist/voice/lines.json', 'w'), ensure_ascii=False, indent=0)
    from collections import Counter; print(len(out), 'lines', sum(len(l['text']) for l in out), 'characters', dict(Counter(l['who'] for l in out)))
    if '--check' in sys.argv:  # lines the game printed as UNVOICED: which ones does this script still not know?
        miss = set()
        for f in sys.argv[sys.argv.index('--check') + 1:]:
            for l in open(f):
                if l.startswith('UNVOICED '):
                    w, t, sp = l[9:].rstrip('\n').split('\t')
                    if key(w, t) not in said and not (sp and all(key(w, x) in said for x in sp.split('|'))): miss.add((w, t))
        [print('MISSING', *m) for m in sorted(miss)]; print(len(miss), 'missing')
    if '-v' in sys.argv: [print('DYN', *d) for d in dyn]; [print('LIT', l['who'], l['text']) for l in out]
