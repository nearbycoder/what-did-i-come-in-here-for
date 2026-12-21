"""app icon: Handel, on a door. python3 art/icon.py <handel_front.png>"""
import sys, math
from PIL import Image, ImageDraw, ImageFilter
S = 1024; k = 2
im = Image.new('RGB', (S * k, S * k)); d = ImageDraw.Draw(im)
for y in range(S * k): f = y / (S * k); d.line([(0, y), (S * k, y)], fill=(int(206 - 58 * f), int(70 - 32 * f), int(54 - 22 * f)))
def panel(b, w=26):
    d.rounded_rectangle([v * k for v in b], 40 * k, fill=(150, 42, 34)); d.rounded_rectangle([b[0] * k + w * k, b[1] * k + w * k, b[2] * k - w * k, b[3] * k - w * k], 26 * k, fill=(192, 60, 48))
panel((-120, -300, 460, 330)); panel((564, -300, 1150, 330)); panel((-120, 694, 460, 1300)); panel((564, 694, 1150, 1300))
c = S * k // 2; r = 418 * k
sh = Image.new('L', im.size, 0); ImageDraw.Draw(sh).ellipse([c - r, c - r + 40 * k, c + r, c + r + 40 * k], fill=150); im.paste((50, 10, 14), (0, 0), sh.filter(ImageFilter.GaussianBlur(34 * k)))
for i, col in ((0, (150, 96, 26)), (12, (248, 206, 104)), (40, (206, 146, 48)), (54, (232, 184, 84))): q = r - i * k; d.ellipse([c - q, c - q, c + q, c + q], fill=col)
h = Image.open(sys.argv[1]).convert('RGBA'); a = h.getchannel('A').point(lambda v: 255 if v > 200 else v); rgb = h.convert('RGB').point(lambda v: int(255 * (v / 255) ** .62)); h = Image.merge('RGBA', (*rgb.split(), a)); h = h.crop(h.getbbox()); w = 690 * k; h = h.resize((w, int(h.height * w / h.width * 1.04)), Image.LANCZOS)
import numpy as np
A = np.asarray(h).astype(float) / 255; H, W = A.shape[:2]; yy, xx = np.mgrid[0:H, 0:W]; L = A[..., :3].mean(-1); m = np.ones((H, W))
def soft(cx, cy, rx, ry): return np.clip((((xx / W - cx) / rx) ** 2 + ((yy / H - cy) / ry) ** 2 - .85) / .2, 0, 1)
for b in ((.285, .375, .135, .135), (.715, .375, .135, .135)): m *= soft(*b)          # leave the eyes alone
shade = np.clip(.30 + .95 * L, 0, 1.15); gold = np.stack([np.clip(shade * 1.02, 0, 1), np.clip(shade * .74 + .25 * np.clip(L - .6, 0, 1), 0, 1), np.clip(shade * .24 + 1.1 * np.clip(L - .6, 0, 1), 0, 1)], -1)
A[..., :3] = A[..., :3] * (1 - m[..., None] * .8) + gold * m[..., None] * .8; h = Image.fromarray((np.clip(A, 0, 1) * 255).astype('uint8'), 'RGBA')
im.paste(h, (c - h.width // 2, c - h.height // 2), h); im = im.resize((S, S), Image.LANCZOS)
im.save('art/icon.png'); im.save('game/Assets/Icon.png'); im.resize((192, 192), Image.LANCZOS).save('game/Assets/WebGLTemplates/Wdi/TemplateData/icon-192.png'); im.resize((512, 512), Image.LANCZOS).save('game/Assets/WebGLTemplates/Wdi/TemplateData/icon-512.png')
