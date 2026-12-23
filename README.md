# GrassShader

Real grass blades for School of Dragons (SoDOff), as a BepInEx mod: they grow wherever the game's own ground is painted as
grass, and never on the paths.

## Install

You need the SoDOff School of Dragons client on Windows (or Linux with Wine), and a graphics card that does DirectX 11
(the grass needs its geometry and tessellation shaders; the game's default on Windows, and DXVK under Wine).

1. **BepInEx 5 (x86)**, if you don't have it yet: download `BepInEx_win_x86_5.4.23.x.zip` from
   [BepInEx's releases](https://github.com/BepInEx/BepInEx/releases) (the **x86** one: the game is 32-bit) and unzip it
   into the game's folder, the one with `DOMain.exe` in it. Start the game once and close it: BepInEx makes its
   folders (`BepInEx/plugins`, `BepInEx/config`).
   On Linux with Wine, also set the `winhttp` DLL override to "native, builtin" (`winecfg` → Libraries), or BepInEx
   won't load.
2. Download **`GrassShader-0.1.0.zip`** from this repository's [Releases](../../releases) and unzip it into the game's
   folder. It holds one file, `BepInEx/plugins/GrassShader/GrassShader.dll`.
3. Start the game. To check it loaded: `BepInEx/LogOutput.log` has `Loading [GrassShader 0.1.0]`, and a line
   `grass on ...` for each grassy ground once you're in a zone.

The settings are in the Mods tab with [ModSettings](https://github.com/owenpalmer/ModSettings), where they apply while
you drag; without it, in `BepInEx/config/sodmods.grassshader.cfg`. Grass costs frame time: if the game slows down, lower
Density or Draw distance first.

**Uninstall**: delete `BepInEx/plugins/GrassShader/`. Its settings stay in `BepInEx/config/sodmods.grassshader.cfg`.

PC only (BepInEx doesn't run on the Android client). Tested on Linux (Wine); not yet on Windows.

## Where it grows

The ground is found by its texture, not by name: every model in the loaded zone that wears one of `Grass.GrassTextures`,
and every Unity terrain with one of them as a painted layer.

- `BerkGrass`, in at least 23 of the game's 247 maps: Old Berk (37 models: the paths, the Great Hall's terraces, the cliff
  ledges, both towers' rocks, the mountain top, the sea stacks and the islands all around), the School, the Training Academy,
  the Lookout, Berk's docks and farm, some race tracks; and a terrain layer in New Berk, Vanaheim, Deathsong, the Auction
  Island and the Berk farm.
- `BerkNewGrass01`: New Berk's models (33 grounds). It has two path masks of its own that work like Old Berk's.
- `SnogSnowRock`, Snoggletog's snow (the public server's December maps, `server/asset-sets/`; the Seasons mod switches):
  green blades with frost on them, with the Snowy grass settings.
- Each island's own: Vanaheim, Zippleback, Hobblegrunt, Mudraker, Tradewind, the Wilderness, Dragon's Edge, the opening
  island (FTUE), and the Thawfest and Dreadfall farms; a few race tracks, stunt maps and mazes (not tried yet).

Checked in the game: Old Berk, the School, the Training Academy, New Berk, Vanaheim, Zippleback, Hobblegrunt, Mudraker,
Tradewind, the Wilderness, Deathsong, the Berk farm, both event farms and Dragon's Edge; the Auction Island and FTUE only partly.

`ground-survey/` is how they were found: `textures.md` lists every texture on walkable model ground in 231 of the maps (16 are
encrypted), with area and maps (`ground.py`, then `textures.py`); `terrains.txt` every map's terrains, their layers and
billboard grass (`terrains.py`). Both read the map bundles (MapModels' extractor), not the running game. Moss, rock and the
ready-made tufts (`*_Alpha`) are left out; the Hidden World has no grass ground, only blue tufts.

- **Terrains**: blades grow where a grass layer is painted, and where the terrain's own billboard grass stood (a metre or so
  around each); the billboards are turned off (the game turns them on again after a zone loads, so this is checked every
  frame). Many islands are models laid over a terrain, whose hidden parts are baked black: only the terrain that is the top
  surface seen from above gets grass. The shape is made from the heightmap, only where there's grass (the game is 32-bit, and
  New Berk's whole terrain crashed it).
- **Looks**: dead and burnt grass (the Dreadfall farm, Tradewind's dry patches) gets darker, drier blades (`Grass.Looks`).
- Models whose collider mesh the game didn't keep readable (Vanaheim's, the Dreadfall farm's) are read back from the graphics
  card (`Mod/Shape.cs`).

## How it works

The shader is [Velorexe's geometry grass shader](https://github.com/Velorexe/unity-geometry-grass-shader) (public domain),
changed for this game: the graphics card cuts the ground into small triangles and makes one blade per triangle.

- **Where**: ground with paths has a blend mask (`_BlendMap`, red = path), which is read the other way round; on the mountain
  top the grass is the painted-on texture, so there red is grass. Ground without a mask is grass all over (the ledges: one
  material of a cliff model). Grass gets thinner and shorter over mask values 0.25 to 0.85 instead of ending at a line. Nothing grows on steep ground,
  or through what lies on it: stones, stairs, rocks and houses are drawn once from straight above into a map of the free
  height over the ground, and a blade needs about twice its own height. What quests put in the scene counts too
  (`_QuestObjects`: the dragon's burrow by the Great Hall), if it's there when the zone loads or when the grass around it is made.
- **Around you**: the ground is divided into 16 m cubes, and a cube's grass is made when a camera comes within 12 m of seeing
  it (about 1.5 ms each, at most a few a frame) and dropped 20 s after the last one left. Old Berk has 12,600 cubes, nearly
  all on the islands; around the player it's 100 to 250, about 25 MB.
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

## Settings

Two sections, each with a **Show** toggle for its blades. **Green grass**: density (blades per square metre), height, thickness, draw distance, wind, whether the
ground shows its own grass image (off: plain green in the image's average colour; the mask still decides where blades
grow), and grass on farm plots (off: the farm's grid, its `...BuildArea`, stays bare; the rest of the farm keeps its
grass). **Snowy grass** (Snoggletog's snow, `Grass.Snow`): its own density, height, thickness, draw distance and wind,
frost (how white the blades are, most at the tips), weighed down by snow (0: upright; 1: curled over flat, tips
hanging; the blades bend in an arc of their own length and sway less) and bare snow between tufts (0: grass all over; higher: clumps, with about that share of the ground bare: the slider
picks the noise value that share of the ground is under, since the noise bunches up around the middle, and the small
gaps between tufts fade in over its first 40%). The
settings that used to be in `[Grass]` carry over to Green grass. The mod's switch turns it
all off and on. The eye in the popup's corner hides the windows' backgrounds, to watch the grass change.

Far blades are never thinner than about a pixel, so a low thickness only shows close by.

Defaults: both kinds 200 blades per m2, 0.4 m tall, 6 cm thick, drawn to 90 m; wind 1.2 on green grass and 0.5 in snow;
frost 1, weighed down by snow 1, bare snow between tufts 0.3. A settings file already there keeps its own values.

## Frame time

At `grass-test`, on the laptop's Intel Iris Xe through DXVK, game camera only (20 renders in a row, with and without
grass in turn, median of 9; differences under about 0.5 ms are noise):

| Blades per m2 | Draw distance | Screen | Without | With | Grass |
|---|---|---|---|---|---|
| 12 | 30 m | 960x600 | 4.6 ms | 5.0 ms | +0.4 ms |
| 60 (the old default) | 30 m | 960x600 | 8.5 ms | 9.8 ms | +1.3 ms |
| 120 | 60 m | 960x600 | 7.8 ms | 10.2 ms | +2.5 ms |
| 200 | 60 m | 960x600 | 7.6 ms | 11.2 ms | +3.6 ms |
| 60 | 30 m | 1920x1200 | 21.7 ms | 22.5 ms | +0.8 ms |

That table is from when only `BerkPathTop` had grass. Everything at 200 blades per m2, 3.5 cm and 54 m, 1920x1200, middle of
11 rounds: 4 ms on the plaza, 6 ms at `grass-test`, 7 ms on the island, 9 ms in the views with the most path grass on
screen, 8 to 10 ms looking up at the Great Hall (it was 14 ms before the depth pass stopped at thin blades and the blades
carried less data). Nearly all of it goes with the number of blades; the screen's size matters much less.

The ledges, measured the same way against the paths and the Great Hall alone: 0 to 1 ms more in the village, 6 ms on a tower's
rock (nearly nothing before), 7 ms on an island's slope. In the School: 6 ms by the shops, 10 ms by the pond's meadow. In New Berk:
11 ms at `grass-newberk`, 10 ms by the skull house, 8 ms on the stage's meadow, 4 ms flying over the plaza.

"Without" moves between rows because the laptop slows its graphics chip down as it warms up; compare within a row.

## Known gaps

- The ground is cut as finely far away as close by, and the blades that aren't wanted there are thrown away again.
- Ground that isn't part of a static batch, or whose collider is another model, gets no grass.
- Terrains with billboard grass but no grass layer keep their billboards (the Warlord island, the Dreadfall race track, Cenote).
- Where a terrain had a lone billboard tuft on bare ground, the blades make a patch a few metres wide (sand by Dragon's
  Edge's cove).
- Under trees a terrain gets grass (leaves have no colliders to cover it).
- In shallow water the blades stand in it like reeds (the School's pond).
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
Ubuntu: WaterShader's `UNITY-LINUX.md`. The test spots are the scenarios `grass-test` (Old Berk),
`grass-sea` (blades against water) and `grass-newberk` (`sod go NAME`).

## Code

- `Mod/Grass.cs`: finds the ground, makes its material, makes the cubes' grass and draws it for each game camera; install/undo.
- `Mod/Patches.cs`: cuts one cube of the ground mesh into even pieces (at most 2 m), with buffers it reuses: garbage made
  while flying cost a 70 ms stop every few seconds. The visible mesh is part of a static batch and can't be read, so the
  shape comes from the MeshCollider's mesh.
- `Mod/Terrains.cs`: grass on Unity terrains (the shape from the heightmap, the mask from the paint and the billboards).
- `Mod/Shape.cs`: a readable copy of a mesh the game didn't keep readable, read back from the graphics card.
- `Mod/Space.cs` (with `SpaceAbove.shader`): the map of the free height over a cube's ground.
- `Mod/Wind.cs`: the noise texture for gusts and colour patches. `Mod/Settings.cs`: the settings.
- `unity/Assets/GrassShader/`: `CustomTessellation.cginc` (how finely each piece is cut; drops the ones that can't show),
  `GeometryGrass.cginc` (the blades), `GeometryGrass.shader` (the colour pass and the depth pass).

To measure somewhere the camera isn't, call `Grass.Prepare(position)` first (`sod eval`): it makes all the grass around there.

Two things to know when changing it: `Graphics.DrawMesh` from `Camera.onPreCull` lasts for that one render of the camera;
and cameras other mods render by hand (WaterShader's reflection) are disabled ones, which is how they're left out.
