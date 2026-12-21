"""tools/siteimg.py <shots dir>: every picture on the site, from game renders"""
import os, sys, json, subprocess
from PIL import Image
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); S = sys.argv[1]; P = f'{R}/art/press'; O = f'{R}/site/img'
def save(im, n, w, q=82): im = im.resize((w, round(im.height * w / im.width)), Image.LANCZOS); im.save(f'{O}/{n}.webp', quality=q, method=6)
hall = Image.open(f'{P}/hall.png').convert('RGB'); save(hall, 'hall', 2400, 80); save(hall.crop((900, 0, 2050, 1350)), 'hall-s', 900, 78)
for i in range(1, 11): im = Image.open(f'{S}/r{i:02d}_a_spawn.jpg'); save(im, f'room-{i}', 1600, 80); w = im.width; save(im.crop((int(w * .33), 0, int(w * .67), im.height)), f'room-{i}-s', 360, 76)
def cut(n): im = Image.open(f'{P}/{n}.png').convert('RGBA'); return im.crop(im.getchannel('A').point(lambda v: 255 if v > 8 else 0).getbbox())
for n, w in dict(handel_left=300, matchbox=560, sock=260, **{f'mem_{i}': 340 for i in (2, 3, 5, 7, 8, 9)}).items(): save(cut(n), n, w)
h = cut('handel_blank'); save(h, 'handel', 780, 86)
D = ['door_kitchen', 'door_bureau', 'door_train', 'door_toy', 'door_dark', 'door_crypt', 'door_hatch', 'door_ice', 'door_hotel', 'door_mind']; geo = []
for d in D:
    a = Image.open(f'{P}/{d}.png').convert('RGBA'); b = a.getchannel('A').point(lambda v: 255 if v > 8 else 0).getbbox(); l = Image.open(f'{P}/{d}_leaf.png').convert('RGBA'); lb = l.getchannel('A').point(lambda v: 255 if v > 8 else 0).getbbox(); f = Image.open(f'{P}/{d}_frame.png').convert('RGBA')
    save(l.crop(b), d + '_leaf', 300); save(f.crop(b), d + '_frame', 300); W, H = b[2] - b[0], b[3] - b[1]; geo.append((W / H, (lb[1] - b[1]) / H * 100, (lb[0] - b[0]) / W * 100, (b[2] - lb[2]) / W * 100)); print(d, [round(x, 2) for x in geo[-1]])
Image.open(f'{R}/art/icon.png').resize((256, 256), Image.LANCZOS).save(f'{O}/icon.png')
if os.path.exists(f'{R}/dist/cheat-sheet.pdf'):
    subprocess.run(['pdftoppm', '-r', '70', '-png', f'{R}/dist/cheat-sheet.pdf', f'{R}/dist/sheet'], check=True); g = sorted(x for x in os.listdir(f'{R}/dist') if x.startswith('sheet-'))
    for k, i in enumerate((0, 2, 9)): save(Image.open(f'{R}/dist/{g[i]}').convert('RGB'), f'sheet-{k}', 560, 82)
