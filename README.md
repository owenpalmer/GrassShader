# GrassShader

Real grass blades on Old Berk (School of Dragons, SoDOff), as a BepInEx mod: they grow wherever the game's own ground
is painted as grass, and never on the paths. On all six of Old Berk's path grounds: `BerkPathTop` (the village's upper
level), `BerkPathPlaza`, `BerkPathMiddle`, `BerkPathSide`, `BerkBottom` and the far island's `BerkPathBGIsland`. They share
one material and mask. And on the Great Hall's terraces, which are part of a cliff model (`BerkRockCliffs03`): one of its
two materials is grass all over, without a mask. The green on the other cliff tops and ledges is that same material; those
models only need adding to `Grass.Models`.

The shader is [Velorexe's geometry grass shader](https://github.com/Velorexe/unity-geometry-grass-shader) (public domain),
changed for this game: the graphics card cuts the ground into small triangles and makes one blade per triangle.

- **Where**: the ground material's blend mask (`_BlendMap`, red = path) is read the other way round. Grass gets thinner and
  shorter over mask values 0.25 to 0.85 instead of ending at a line. Nothing grows on steep ground,
  or through what lies on it: stones, stairs, rocks and houses are drawn once from straight above into a map of the free
  height over the ground, and a blade needs about twice its own height. What quests put in the scene counts too
  (`_QuestObjects`: the dragon's burrow by the Great Hall), if it's there when the zone loads.
- **Colour and light**: a blade takes the ground texture's colour and the ground's lightmap at its foot, so it sits in the
  same baked sun and shadow; shadows of moving things (dragons) are taken off the way the game's ground does it. Darker
  at the foot, light and dark patches some metres across, a few dry blades.
- **Distance**: from a third of the draw distance, blades thin out one by one; they stay at least a pixel wide.
- **Depth**: the blades are in the camera's depth texture, for the water and effects that read it. With anti-aliasing
  (the game's default is 2x MSAA) a blade is only put in where it covers a whole pixel: at its edges the pixel is part
  water, and the water would take the blade's depth for its own bottom, turn clear and show the sky under the horizon,
  as bright dots around the tips. At 2x, about 85% of the grass's pixels stay in,
  close by. Where blades are thinner than 1.5 pixels (`_DepthPixels`; 24 m away at 3.5 cm and 1200 lines) the depth pass
  stops: hardly any would get in, and each costs as much as a visible one.

It changes only what's drawn. Nothing is added to the scene, and the game's ground stays as it is (hiding its grass image is
a property on the renderer, taken off again).

## Settings (Mods tab, live)

Density (blades per square metre), height, thickness, draw distance, wind, and whether the ground shows its own grass
image (off: plain green in the image's average colour; the mask still decides where blades grow). The mod's switch turns it
all off and on. The windows' backgrounds are hidden while these settings are open (ModSettings' `SeeThroughSettings`).

Far blades are never thinner than about a pixel, so a low thickness only shows close by.

## Frame time

At `grass-test`, on the laptop's Intel Iris Xe through DXVK, game camera only (20 renders in a row, with and without
grass in turn, median of 9; differences under about 0.5 ms are noise):

| Blades per m2 | Draw distance | Screen | Without | With | Grass |
|---|---|---|---|---|---|
| 12 | 30 m | 960x600 | 4.6 ms | 5.0 ms | +0.4 ms |
| **60** (default) | **30 m** | 960x600 | 8.5 ms | 9.8 ms | +1.3 ms |
| 120 | 60 m | 960x600 | 7.8 ms | 10.2 ms | +2.5 ms |
| 200 | 60 m | 960x600 | 7.6 ms | 11.2 ms | +3.6 ms |
| 60 | 30 m | 1920x1200 | 21.7 ms | 22.5 ms | +0.8 ms |

That table is from when only `BerkPathTop` had grass. Everything at 200 blades per m2, 3.5 cm and 54 m, 1920x1200, middle of
11 rounds: 4 ms on the plaza, 6 ms at `grass-test`, 7 ms on the island, 9 ms in the views with the most path grass on
screen, 8 to 10 ms looking up at the Great Hall (it was 14 ms before the depth pass stopped at thin blades and the blades
carried less data). Nearly all of it goes with the number of blades; the screen's size matters much less.

"Without" moves between rows because the laptop slows its graphics chip down as it warms up; compare within a row.

## Known gaps

- The ground is cut as finely far away as close by, and the blades that aren't wanted there are thrown away again.
- No light from torches on the blades (the shader's additive lights pass is left out: it would draw the grass again per
  light), and blades cast no shadows.

## Building

The game can't compile shaders: it ships as an AssetBundle compiled by Unity 2021.3.16f1 (the game's version) and embedded
in the DLL. `bundle/grassshader` is committed, so building the plugin needs no Unity. To change the shader:

```bash
./build-bundle.sh            # compile unity/Assets/GrassShader/GeometryGrass.shader into bundle/grassshader
sod reload GrassShader       # rebuild the plugin and swap it into the running game
```

`build-bundle.sh` works as in WaterShader (a windowed Unity editor kept open as a build server); setting up Unity on
Ubuntu: WaterShader's `UNITY-LINUX.md`. The test spot is the `grass-test` scenario (`sod go grass-test`).

## Code

- `Mod/Grass.cs`: finds the ground, makes its material, draws the chunks for each game camera; install/undo.
- `Mod/Patches.cs`: cuts the ground mesh into even pieces (at most 2 m) in 16 m chunks. The visible mesh is part of a
  static batch and can't be read, so the shape comes from the MeshCollider's mesh.
- `Mod/Space.cs` (with `SpaceAbove.shader`): the map of the free height over the ground.
- `Mod/Wind.cs`: the noise texture for gusts and colour patches. `Mod/Settings.cs`: the settings.
- `unity/Assets/GrassShader/`: `CustomTessellation.cginc` (how finely each piece is cut; drops the ones that can't show),
  `GeometryGrass.cginc` (the blades), `GeometryGrass.shader` (the colour pass and the depth pass).

Two things to know when changing it: `Graphics.DrawMesh` from `Camera.onPreCull` lasts for that one render of the camera;
and cameras other mods render by hand (WaterShader's reflection) are disabled ones, which is how they're left out.
