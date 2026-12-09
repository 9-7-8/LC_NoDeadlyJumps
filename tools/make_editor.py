"""python -I tools/make_editor.py
Builds docs/index.html (the settings editor, served by GitHub Pages) from docs/template.html, docs/tiles.json (the survey's
tiles and pictures) and the defaults in src/NoDeadlyJumps/Tiles.cs, so the page's defaults always match the mod's.
Stops if a tile on the page isn't in the mod's list or the other way round."""
import json, os, re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
src = open(os.path.join(ROOT, "src", "NoDeadlyJumps", "Tiles.cs"), encoding="utf-8").read()
known = re.findall(r'\("([^"]+)", "[^"]+", "[^"]+", (true|false)\)', src)
tiles = json.load(open(os.path.join(ROOT, "docs", "tiles.json"), encoding="utf-8"))
names = {n for n, _ in known}
page = {t["id"] for t in tiles}
assert names == page, f"tile lists differ: only in the mod {names - page}, only on the page {page - names}"
for t in tiles:
    for p in t["pics"]:
        assert os.path.exists(os.path.join(ROOT, "docs", p)), "missing picture " + p
defaults = [n for n, on in known if on == "true"]
html = open(os.path.join(ROOT, "docs", "template.html"), encoding="utf-8").read()
html = html.replace("/*TILES*/[]", json.dumps(tiles)).replace("/*DEFAULTS*/[]", json.dumps(defaults))
open(os.path.join(ROOT, "docs", "index.html"), "w", encoding="utf-8", newline="\n").write(html)
print(f"docs/index.html: {len(tiles)} tiles, {len(defaults)} taken out by default")
