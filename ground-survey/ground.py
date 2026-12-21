import sys, os, json, math, time, traceback, multiprocessing as mp
sys.path.insert(0, "/mnt/shared/SoDOff/client-mods/MapModels/tools")
import extract as X
X.xp3 = lambda m, v: tuple(m[r][0]*v[0] + m[r][1]*v[1] + m[r][2]*v[2] + m[r][3] for r in range(3))
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "maps")

def one(bundle):
    out = os.path.join(OUT, bundle + ".json")
    if os.path.exists(out): return bundle, 0, "have"
    t0 = time.time(); acc = {}
    try:
        sc = X.Scene(bundle); mats = {}; texn = {}
        def tex(ptr):
            k = (ptr.file_id, ptr.path_id)
            if k not in texn:
                try: texn[k] = ptr.read().m_Name
                except Exception as e: texn[k] = "?%d" % (ptr.path_id & 0xffffffff)
            return texn[k]
        def mat(ptr):
            k = (ptr.file_id, ptr.path_id)
            if k not in mats:
                try:
                    m = ptr.read(); sh = ""
                    try:
                        s = m.m_Shader.read(); sh = s.m_ParsedForm.m_Name if getattr(s, "m_ParsedForm", None) else s.m_Name
                    except Exception: pass
                    mats[k] = (m.m_Name, sh, {n: tex(v.m_Texture) for n, v in m.m_SavedProperties.m_TexEnvs if v.m_Texture.path_id}, m.m_CustomRenderQueue)
                except Exception: mats[k] = None
            return mats[k]
        arr = {}
        groups, _ = X.gather(sc)
        for parts in groups.values():
            for p in parts:
                name, verts, norms, uvs, subs = p["mesh"]
                M = None if p["batched"] else sc.world(p["tr"])
                flip = M is not None and (M[0][0]*(M[1][1]*M[2][2]-M[1][2]*M[2][1])-M[0][1]*(M[1][0]*M[2][2]-M[1][2]*M[2][0])+M[0][2]*(M[1][0]*M[2][1]-M[1][1]*M[2][0])) < 0
                go = sc.gameobject(p["tr"]); coll = False
                for c in go.m_Component:
                    ptr = c.component if hasattr(c, "component") else c
                    if ptr.type.name == "MeshCollider": coll = True
                for k, si in enumerate(p["subs"]):
                    if si >= len(subs) or not len(subs[si]) or not p["mats"]: continue
                    m = mat(p["mats"][min(k, len(p["mats"]) - 1)])
                    if m is None: continue
                    up = 0.0; seen = {}
                    def at(i):
                        q = seen.get(i)
                        if q is None: q = seen[i] = verts[i][:3] if M is None else X.xp3(M, verts[i])
                        return q
                    for i0, i1, i2 in subs[si]:
                        (ax, ay, az), (bx, by, bz), (cx, cy, cz) = at(i0), at(i1), at(i2)
                        ux, uy, uz, wx, wy, wz = bx-ax, by-ay, bz-az, cx-ax, cy-ay, cz-az
                        ny = uz*wx - ux*wz
                        if flip: ny = -ny
                        if ny <= 0: continue
                        nx, nz = uy*wz - uz*wy, ux*wy - uy*wx
                        n = math.sqrt(nx*nx + ny*ny + nz*nz)
                        if ny > 0.6 * n: up += n / 2
                    if up < 5: continue
                    e = acc.setdefault(json.dumps([m[0], m[1], m[2], m[3]], sort_keys=True), [0, 0, 0, []])
                    e[0] += up; e[1] += up if coll else 0; e[2] = max(e[2], up)
                    e[3].append((round(up), "/".join(p["names"][-2:])))
        res = [dict(zip(("mat", "shader", "tex", "queue"), json.loads(k)), up=round(e[0]), coll=round(e[1]), big=round(e[2]), names=[n for _, n in sorted(e[3], reverse=True)[:4]]) for k, e in acc.items()]
        json.dump(sorted(res, key=lambda r: -r["up"]), open(out, "w"))
        return bundle, time.time() - t0, len(res)
    except Exception:
        return bundle, time.time() - t0, "FAILED " + traceback.format_exc()[-600:]

if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True); os.nice(15)
    todo = sys.argv[1:] or sorted(os.listdir(X.SCENE_DIR), key=lambda b: os.path.getsize(os.path.join(X.SCENE_DIR, b)))
    with mp.Pool(3, maxtasksperchild=4) as pool:
        for i, (b, s, n) in enumerate(pool.imap_unordered(one, todo)): print(i + 1, b, round(s, 1), n, flush=True)
