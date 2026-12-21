"""Every colour texture on walkable ground (upward faces with a MeshCollider), from maps/*.json (made by ground.py)."""
import json, glob, os, re, collections
HERE = os.path.dirname(os.path.abspath(__file__))
HAVE = {"BerkGrass", "BerkNewGrass01"}            # Grass.GrassTextures
GRASSY = re.compile(r"grass|meadow|lawn|turf", re.I)
MOSSY = re.compile(r"moss", re.I)
WATER = re.compile(r"AQUAS|Water", re.I)
t = collections.defaultdict(lambda: {"area": 0, "maps": collections.Counter(), "slots": set(), "shaders": set(), "objs": collections.Counter()})
for f in sorted(glob.glob(os.path.join(HERE, "maps", "*.json"))):
    m = os.path.basename(f)[:-5]
    for r in json.load(open(f)):
        if not r["coll"] or WATER.search(r["shader"]): continue
        for slot in ("_MainTex", "_SecondaryTex"):
            n = r["tex"].get(slot)
            if not n: continue
            e = t[n]; e["area"] += r["coll"]; e["maps"][m] += r["coll"]; e["slots"].add(slot + (" (mask)" if "_BlendMap" in r["tex"] else ""))
            e["shaders"].add(r["shader"])
            for o in r["names"][:2]: e["objs"][f"{m}: {o}"] += 1
rows = sorted(t.items(), key=lambda kv: -kv[1]["area"])
def flag(n): return "**have**" if n in HAVE else ("grass" if GRASSY.search(n) else "moss" if MOSSY.search(n) else "")
L = ["# Textures on walkable ground", "",
     f"{len(rows)} colour textures (`_MainTex`, or `_SecondaryTex` on masked terrain) on upward faces (steeper than ~53 deg left out) of",
     f"models with a MeshCollider, in {len(glob.glob(os.path.join(HERE, 'maps', '*.json')))} of the 247 maps (16 are encrypted and were skipped: see ground2.log).",
     "Area is in m2 of collider-backed upward faces, summed over maps. **have** = already in `Grass.GrassTextures`; grass / moss = the name says so (a guess from the name only: check the picture).", "",
     "## Grass by name", "", *[f"- {flag(n)} `{n}`: {e['area']:,} m2, {', '.join(k for k, _ in e['maps'].most_common(4))}" for n, e in rows if flag(n)], "", "## All", "",
     "| | Texture | Area m2 | Maps | Slot | Biggest maps | Example objects |", "|---|---|---|---|---|---|---|"]
for n, e in rows:
    flag = "**have**" if n in HAVE else ("grass" if GRASSY.search(n) else "moss" if MOSSY.search(n) else "")
    big = ", ".join(f"{k}" for k, _ in e["maps"].most_common(3))
    ob = "; ".join(k for k, _ in e["objs"].most_common(2))
    L.append(f"| {flag} | `{n}` | {e['area']:,} | {len(e['maps'])} | {', '.join(sorted(e['slots']))} | {big} | {ob} |")
open(os.path.join(HERE, "textures.md"), "w").write("\n".join(L) + "\n")
print(len(rows))
