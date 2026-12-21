"""Every character the game draws must be baked into a font, or WebGL shows a box. Run: python3 tools/check_glyphs.py"""
import glob, os, sys
from fontTools.ttLib import TTFont
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
listed = set(open('game/Assets/Editor/Pipeline.cs').read())
have = set().union(*(TTFont(f).getBestCmap() for f in glob.glob('game/Assets/Resources/Fonts/*.ttf')))
bad = {(c, os.path.basename(f)) for f in glob.glob('game/Assets/Scripts/**/*.cs', recursive=True) for c in open(f).read() if 127 < ord(c) < 0x1f000 and (c not in listed or ord(c) not in have)}
print('missing glyphs:', sorted(bad) if bad else 'none'); sys.exit(bool(bad))
