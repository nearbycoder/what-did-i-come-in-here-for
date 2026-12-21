"""tools/site.py [release dir]: assemble dist/site from site/, the web build and the cheat sheet"""
import os, re, shutil, subprocess, sys
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); O = f'{R}/dist/site'; REL = f'{R}/dist/release'; NAME = 'What-Did-I-Come-In-Here-For'; GH = 'https://github.com/nearbycoder/what-did-i-come-in-here-for'
shutil.copytree(f'{R}/site', O, dirs_exist_ok=True, ignore=shutil.ignore_patterns('.DS_Store')); os.makedirs(f'{O}/audio', exist_ok=True)
for f in sorted(os.listdir(f'{R}/game/Assets/Resources/Audio')):
    m = re.match(r'music_(\w+)\.ogg$', f)
    if m and not os.path.exists(f'{O}/audio/{m[1]}.m4a'): subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', f'{R}/game/Assets/Resources/Audio/{f}', '-c:a', 'aac', '-b:a', '112k', '-movflags', '+faststart', f'{O}/audio/{m[1]}.m4a'], check=True)
def size(k):
    if k == 'pdf': p = f'{R}/dist/cheat-sheet.pdf'
    else: p = f'{REL}/{NAME}-{k}'
    return f'{os.path.getsize(p) / 1048576:.0f} MB' if os.path.exists(p) else 'Download'
pages = len(re.findall(rb'/Type\s*/Page[^s]', open(f'{R}/dist/cheat-sheet.pdf', 'rb').read())) or 23
h = open(f'{R}/site/index.html').read(); h = re.sub(r'\{\{size:([^}]+)\}\}', lambda m: size(m[1]), h).replace('{{relpage}}', f'{GH}/releases/latest').replace('{{rel}}', f'{GH}/releases/latest/download').replace('{{name}}', NAME).replace('{{pages}}', str(pages)); open(f'{O}/index.html', 'w').write(h)
shutil.copy(f'{R}/dist/cheat-sheet.pdf', f'{O}/cheat-sheet.pdf'); open(f'{O}/.nojekyll', 'w').close()
if os.path.exists(f'{R}/dist/Web/index.html'): shutil.copytree(f'{R}/dist/Web', f'{O}/play', dirs_exist_ok=True)
print('site', sum(os.path.getsize(os.path.join(d, f)) for d, _, fs in os.walk(O) for f in fs) // 1048576, 'MB', pages, 'pages')
