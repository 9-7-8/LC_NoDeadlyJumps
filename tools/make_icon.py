"""python -I tools/make_icon.py
Draws release/icon.png (256x256) with code alone: a figure jumping a gap between two ledges over a deep pit, crossed out by a "no" sign."""
import os
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
K = 4  # drawn 4 times bigger, then shrunk, so the edges are smooth
N = 256 * K
s = lambda *v: [x * K for x in v]
im = Image.new("RGB", (N, N), (13, 16, 20))
d = ImageDraw.Draw(im)
for i in range(0, N, 32 * K):  # a faint grid
    d.line([(i, 0), (i, N)], fill=(24, 30, 37), width=K)
    d.line([(0, i), (N, i)], fill=(24, 30, 37), width=K)

METAL, DARK, ORANGE, RED, PIT = (150, 160, 170), (90, 98, 108), (240, 150, 70), (232, 86, 72), (4, 5, 7)
# the pit: dark, getting darker the deeper it goes
for i in range(60):
    c = tuple(int(v * (1 - i / 60)) for v in (40, 44, 52))
    d.rectangle(s(96, 150 + i, 160, 151 + i), fill=c)
d.rectangle(s(96, 210, 160, 240), fill=PIT)
# two ledges: catwalk plates with a rail post at the near edge
d.rectangle(s(30, 146, 96, 158), fill=METAL)
d.rectangle(s(160, 146, 226, 158), fill=METAL)
d.rectangle(s(30, 158, 96, 166), fill=DARK)
d.rectangle(s(160, 158, 226, 166), fill=DARK)
# a figure mid-jump over the gap (gender neutral: a plain suit and helmet)
d.ellipse(s(118, 66, 140, 88), fill=ORANGE)                      # helmet
d.line(s(129, 88, 126, 118), fill=ORANGE, width=9 * K)            # body
d.line(s(128, 96, 108, 84), fill=ORANGE, width=6 * K)             # back arm up
d.line(s(128, 96, 150, 90), fill=ORANGE, width=6 * K)             # front arm reaching
d.line(s(126, 118, 108, 130), fill=ORANGE, width=7 * K)           # back leg
d.line(s(126, 118, 146, 124), fill=ORANGE, width=7 * K)           # front leg
d.line(s(146, 124, 152, 136), fill=ORANGE, width=7 * K)
# the "no" sign over it
d.ellipse(s(26, 26, 230, 230), outline=RED, width=16 * K)
d.line(s(56, 56, 200, 200), fill=RED, width=16 * K)
os.makedirs(os.path.join(ROOT, "release"), exist_ok=True)
out = os.path.join(ROOT, "release", "icon.png")
im.resize((256, 256), Image.LANCZOS).save(out)
print("saved", out, os.path.getsize(out), "bytes")
