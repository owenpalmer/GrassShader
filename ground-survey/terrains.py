import sys, os, multiprocessing as mp
sys.path.insert(0, "/mnt/shared/SoDOff/client-mods/MapModels/tools")
import extract as X

def one(b):
    try:
        sc = X.Scene(b); out = []
        for obj in sc.env.objects:
            if obj.type.name != "Terrain": continue
            t = obj.read(); d = t.m_TerrainData.read()
            go = t.m_GameObject.read().m_Name
            sd = d.m_SplatDatabase
            layers = []
            for lp in getattr(sd, "m_TerrainLayers", []) or []:
                try:
                    l = lp.read(); layers.append(l.m_DiffuseTexture.read().m_Name)
                except Exception as e: layers.append("?")
            for sp in getattr(sd, "m_Splats", []) or []:
                try: layers.append(sp.texture.read().m_Name)
                except Exception: pass
            det = []
            for p in getattr(d.m_DetailDatabase, "m_DetailPrototypes", []) or []:
                try:
                    tx = p.prototypeTexture
                    det.append(tx.read().m_Name if tx.path_id else (p.prototype.read().m_Name if p.prototype.path_id else "-"))
                except Exception: det.append("?")
            out.append(f"{go}: layers {layers} details {det}")
        return b, out
    except Exception as e:
        return b, ["FAILED " + str(e)[:80]]

if __name__ == "__main__":
    todo = sorted(os.listdir(X.SCENE_DIR), key=lambda b: os.path.getsize(os.path.join(X.SCENE_DIR, b)))
    with mp.Pool(3) as pool:
        for b, out in pool.imap_unordered(one, todo):
            if out: print(b, *out, sep="\n  ", flush=True)
