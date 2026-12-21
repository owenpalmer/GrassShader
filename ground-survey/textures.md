# Textures on walkable ground

804 colour textures (`_MainTex`, or `_SecondaryTex` on masked terrain) on upward faces (steeper than ~53 deg left out) of
models with a MeshCollider, in 231 of the 247 maps (16 are encrypted and were skipped: see ground2.log).
Area is in m2 of collider-backed upward faces, summed over maps. **have** = already in `Grass.GrassTextures`; grass / moss = the name says so (a guess from the name only: check the picture).

## Grass by name

- **have** `BerkGrass`: 6,942,871 m2, hubberkdo, trackdo09, trackdo02, berkcloudsdo
- grass `FarmDFGrassDead`: 1,150,402 m2, farmingdreadfalldo
- grass `BerkNewGrass`: 996,814 m2, strunestone06mapdo, strunestone07mapdo, stcurseofhgmap01do, strunestone03mapdo
- grass `Track01Grass`: 906,949 m2, trackdo01
- moss `ThawfestTrackCliffRockMoss`: 502,014 m2, trackdo16
- grass `FTUEGrassMoss`: 500,185 m2, hubftuedo
- grass `FTUEGrass`: 500,185 m2, hubftuedo
- **have** `BerkNewGrass01`: 361,388 m2, hubberknewdo
- grass `RaceTrack19Grass`: 262,478 m2, trackdo19
- grass `RaceTrack19GrassRocks`: 262,478 m2, trackdo19
- grass `ZipplebackIslandGrass`: 248,017 m2, zipplebackislanddo
- grass `HobblegruntIslandGrass`: 222,995 m2, hobblegruntislanddo
- grass `VanaheimGrassA`: 218,538 m2, hubvanaheimdo, hubvanaheimnightdo
- grass `MudrakerGrass`: 203,183 m2, mudrakerislanddo
- grass `TradewindIslandGrassTex`: 140,915 m2, hubtradewindislanddo, stsandbuster02mapdo
- moss `DeathSongIslandRockMoss`: 98,240 m2, hubdeathsongislanddo
- grass `STZGrass`: 81,168 m2, stcurseofhgmap02do, stzipplewraith01mapdo
- grass `WildernessGrass`: 61,226 m2, hubwilderness01do
- grass `ThawfestTrackGrass`: 27,285 m2, trackdo16
- grass `TrackHWTerrainGrass_Alpha`: 24,869 m2, trackdo14
- grass `DEGrass`: 22,677 m2, hubdragonsedgedo
- moss `FTUEMossRock`: 22,107 m2, hubftuedo
- grass `FarmDFGrassDeadEdge`: 19,919 m2, farmingdreadfalldo
- moss `StableBWMoss`: 13,866 m2, dragonstablebewilderbeastintdo, valkahideoutintdo
- moss `ArcticMossRock`: 13,108 m2, hubarcticintdo
- moss `Floor02Moss`: 8,861 m2, hubcenoteint01do
- moss `StableBWRockMoss`: 7,041 m2, valkahideoutintdo, dragonstablebewilderbeastintdo
- grass `MazeBorkGrass`: 4,602 m2, mazethawfestdo
- grass `HWTerrainGrass_Alpha`: 3,567 m2, hubhiddenworlddo
- grass `FarmThawfestGrass`: 3,081 m2, farmingthawfestdo
- moss `TitanMossRock`: 2,685 m2, titanislanddo
- moss `StableBWBasaltRockMossTex`: 1,748 m2, dragonstablebewilderbeastintdo, valkahideoutintdo
- moss `CenoteINTRuinsDecorAMoss`: 1,156 m2, hubcenoteint01do
- grass `SMGrass`: 987 m2, mazespringdo
- grass `SpringMazeGrassRock`: 972 m2, mazespringdo
- moss `CenoteINTMossRock`: 793 m2, hubcenoteint02do
- grass `StableHWTerrainGrass_Alpha`: 136 m2, dragonstablehiddenworldintdo

## All

| | Texture | Area m2 | Maps | Slot | Biggest maps | Example objects |
|---|---|---|---|---|---|---|
| **have** | `BerkGrass` | 6,942,871 | 17 | _MainTex, _MainTex (mask), _SecondaryTex (mask) | hubberkdo, trackdo09, trackdo02 | berkcloudsdo: BGIsland/BGIsland 1; berkcloudsdo: BGIsland/BGSeaStack |
|  | `Snow` | 6,010,137 | 4 | _MainTex | trackdo05, trackdo04, trackdo11 | trackdo04: PfRacingTrackSnow_Narrower/RacingTrackSnow_NarrowerMesh; trackdo05: PfRacingTrackSnow_Narrower/RacingTrackSnow_NarrowerMesh |
|  | `FSNightmareRock01` | 3,647,519 | 2 | _MainTex | trackdo10, trackdo08 | trackdo10: FSNightmareSCurve/SCurve01; trackdo08: FSNightmareSCurve/SCurve01 |
|  | `FSGronckleRock03` | 3,226,416 | 3 | _MainTex | trackdo06, trackdo07, openoceando | openoceando: PfEOSeaStackStart_Larger/EOSeaStackStartMesh; openoceando: FSGSeaStack01/SeaStack01 |
|  | `VolcanicRockA` | 2,475,352 | 2 | _MainTex | trackdo08, trackdo10 | trackdo08: FSNSeaStack04/FSNSeaStack04Mesh; trackdo08: FSNSeaStackTunnel/SeaStackTunnel |
|  | `RTDreadfallDirt` | 2,167,817 | 2 | _MainTex, _SecondaryTex (mask) | trackdo12, trackdo13 | trackdo12: LightBlock/Floor; trackdo12: Track12DreadfallDraw/Dirt02 |
|  | `Track20SeaRock` | 1,408,700 | 1 | _MainTex | trackdo20 | trackdo20: Track20Draw/RockShards01; trackdo20: Track20Draw/RockCave01 |
|  | `HWCaveDirt` | 1,259,707 | 3 | _MainTex | hubhiddenworldnbdo, hubhiddenworlddo, hubhiddenworldnbintdo | hubhiddenworlddo: CenterPillar/WaterBottom; hubhiddenworlddo: CavePlatforms/Platforms01 |
|  | `HWCaveRockA` | 1,168,920 | 1 | _MainTex | hubhiddenworlddo | hubhiddenworlddo: CavePlatforms/CaveBottomPlane; hubhiddenworlddo: OuterWAll/OutterWall03 |
| grass | `FarmDFGrassDead` | 1,150,402 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: BG/BGGrass04; farmingdreadfalldo: BG/BGGrass02 |
|  | `ArcticDirtySnowRaceTrack03` | 1,094,467 | 1 | _MainTex | trackdo03 | trackdo03: RaceTrack03Draw/RaceTrack03Piece011; trackdo03: RaceTrack03Draw/RaceTrack03Piece08 |
| grass | `BerkNewGrass` | 996,814 | 4 | _MainTex, _MainTex (mask) | strunestone06mapdo, strunestone07mapdo, stcurseofhgmap01do | stcurseofhgmap01do: STNewBerkIslandDraw/Island02; stcurseofhgmap01do: STNewBerkIslandDraw/Island01 |
|  | `FSGronckleRockFloor01` | 977,128 | 2 | _MainTex | trackdo07, trackdo06 | trackdo06: RTGronckle_90Easy/RTGronckle_90EasyMesh; trackdo06: RTGronckleNarrower/RTGronckleNarrowerMesh |
| grass | `Track01Grass` | 906,949 | 1 | _MainTex | trackdo01 | trackdo01: RaceTrack01Draw/Track02Piece_05; trackdo01: RaceTrack01Draw/Track02Piece_04 |
|  | `Track20Slate` | 797,868 | 1 | _MainTex | trackdo20 | trackdo20: Slate/Slate06; trackdo20: Slate/Slate09 |
|  | `SchoolRock_02` | 792,024 | 7 | _MainTex | hubschoolhiddenworlddo, hubschooldo, hublookoutdo | helheimsgatedo: TidePool/Rock; hublookoutdo: ExteriorRock/ExtRock06 |
|  | `FSGronckleRock01` | 685,956 | 6 | _MainTex | trackdo07, trackdo06, openoceanvanaheimdo | openoceanvanaheimdo: FSGRubble02/FSGRubble02Mesh; strunestone04mapdo: FSGBoulderBreakable01/BlockerBase |
|  | `BerkRockCliffs` | 616,564 | 13 | _MainTex, _MainTex (mask) | helheimsgatedo, trackdo02, hubberkdo | helheimsgatedo: PfFSNFSeaStackE/FSNFSeaStackEMesh; helheimsgatedo: PfFSNFSeaStackG/FSNFSeaStackGMesh |
|  | `Track21WarlordStoneWall` | 599,623 | 1 | _MainTex | trackdo21 | trackdo21: WarlordBase/BaseWalls07; trackdo21: WarlordBase/BaseWalls05 |
|  | `Track21GraniteTex` | 525,666 | 1 | _MainTex | trackdo21 | trackdo21: PfTrack21Granite (8)/Track21GraniteMesh; trackdo21: PfTrack21Granite (19)/Track21GraniteMesh |
| moss | `ThawfestTrackCliffRockMoss` | 502,014 | 1 | _MainTex | trackdo16 | trackdo16: Track16NoCLD/OceanFloor; trackdo16: Track16Draw/CliffRock02 |
| grass | `FTUEGrassMoss` | 500,185 | 1 | _MainTex (mask) | hubftuedo | hubftuedo: HubFTUEDraw/GrassTop; hubftuedo: HubFTUEDraw/GrassNav |
| grass | `FTUEGrass` | 500,185 | 1 | _SecondaryTex (mask) | hubftuedo | hubftuedo: HubFTUEDraw/GrassTop; hubftuedo: HubFTUEDraw/GrassNav |
|  | `SCIceWallA` | 496,820 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: ScuttleclawIslandDraw/IceOutcropping_01; scuttleclawislanddo: ScuttleclawIslandDraw/IceOutcropping_02 |
|  | `TrackHWCaveRockGlowB` | 482,566 | 1 | _MainTex | trackdo14 | trackdo14: TrackHW/HWGlowRocks0155; trackdo14: TrackHW/HWGlowrocks0158 |
|  | `Track18GlacierIce` | 479,339 | 1 | _MainTex | trackdo18 | trackdo18: IceCanyon/Ice01; trackdo18: IceCanyon/Ice05 |
|  | `SnowRockCliffA` | 472,827 | 3 | _MainTex | trackdo05, trackdo04, trackdo11 | trackdo04: PfRacingTrackSnow_90/RacingTrackSnow_90Mesh; trackdo05: PfRacingTrackSnow_90/RacingTrackSnow_90Mesh |
|  | `Track20Gneiss` | 471,431 | 1 | _MainTex | trackdo20 | trackdo20: Gneiss/Gneiss03; trackdo20: Gneiss/Gneiss05 |
|  | `FSZipplebackRock01` | 463,106 | 1 | _MainTex | trackdo09 | trackdo09: FSZipplebackDraw/OutCropping02; trackdo09: FSZipplebackDraw/OutCropping03 |
|  | `RTDreadfallCliffRockA` | 462,361 | 2 | _MainTex | trackdo12, trackdo13 | trackdo12: Track12DreadfallDraw/Track12Rock_06; trackdo12: Track12DreadfallDraw/Track12Rock_04 |
|  | `Track21RockCliff` | 430,844 | 1 | _MainTex | trackdo21 | trackdo21: Outside/CliffRock06; trackdo21: Outside/CliffRock05 |
|  | `RTDreadfallCaveDirtDetail` | 426,432 | 2 | _MainTex (mask) | trackdo12, trackdo13 | trackdo12: Track12DreadfallDraw/Dirt02; trackdo13: Track13DreadfallDraw/CaveDirt |
|  | `Track18DirtySnow` | 405,975 | 1 | _MainTex | trackdo18 | trackdo18: IceCanyon/Snow10; trackdo18: Cave/Snow07 |
|  | `DWNewBerkCliffTexture` | 381,491 | 5 | _MainTex | hubberknewdo, strunestone06mapdo, strunestone07mapdo | hubberknewdo: NewBerkBackCliffs/BGCliffs03; hubberknewdo: NewBerkBackCliffs/BGCliffs04 |
|  | `DarkDeepRockB` | 369,747 | 1 | _MainTex | darkdeepdo | darkdeepdo: DarkDeepIslandDraw/RockCliff17; darkdeepdo: DarkDeepIslandDraw/RockCliff05 |
| **have** | `BerkNewGrass01` | 361,388 | 1 | _MainTex, _MainTex (mask) | hubberknewdo | hubberknewdo: NewBerkFrontCliffs/SeaCliff011; hubberknewdo: NewBerkBackCliffs/BGCliffs03 |
|  | `ArtcticGlacierIce_02` | 333,728 | 6 | _MainTex | trackdo04, glacierislanddo, trackdo05 | glacierislanddo: PfFSIceFlow01/RacingTrackSnow_IceFlow01Mesh; trackdo04: PfRacingTrackSnow_IceFlow01/RacingTrackSnow_IceFlow01Mesh |
|  | `RaceTrack17Granite_Albedo` | 324,409 | 2 | _MainTex | trackdo17, hubdreadfallracetrackdo | hubdreadfallracetrackdo: Granite/PfRaceTrack17Granite; trackdo17: _Objects/PfRaceTrack17Granite_01 (32) |
|  | `BerkNewDirt` | 315,448 | 5 | _MainTex, _SecondaryTex (mask) | hubberknewdo, strunestone06mapdo, strunestone07mapdo | hubberknewdo: NewBerkBackCliffs/WaterBottom; hubberknewdo: NewBerkIslandDecor/StablePath |
|  | `OutcastShardA` | 302,456 | 6 | _MainTex | stshipgraveyard01mapdo, shipgraveyarddo, underwatervanaheimdo | shipgraveyarddo: PfRockShardA/OutCastShardA_OutCastShardAMesh; strunestone06mapdo: PfRockShardA/OutCastShardA_OutCastShardAMesh |
|  | `ScaryRock` | 293,946 | 3 | _MainTex | stshipgraveyard01mapdo, shipgraveyarddo, underwatervanaheimdo | shipgraveyarddo: RockStart/RockStartMesh; shipgraveyarddo: RockDragonHead/RockDragonHeadMesh |
|  | `DragonsIslandRockB` | 284,835 | 2 | _MainTex | helheimsgatedo, hubdragonislanddo | helheimsgatedo: DragonSeaStackE/DragonSeaStackEMesh; hubdragonislanddo: DragonSeaStackA/DragonSeastackAMesh |
|  | `Track20WarlordShip04_D02` | 283,922 | 1 | _MainTex | trackdo20 | trackdo20: Ships/Ship01; trackdo20: Ships/Ship06 |
|  | `MudrakerRock01` | 283,680 | 1 | _MainTex, _MainTex (mask) | mudrakerislanddo | mudrakerislanddo: MudrakerIslandDraw/MudrakerIslandDraw04Mesh; mudrakerislanddo: MudrakerIslandDraw/MudrakerIslandDraw01Mesh |
|  | `RaceTrack19CaveDirt` | 272,153 | 1 | _MainTex (mask) | trackdo19 | trackdo19: RaceTrack19CLDs/CaveDirt |
|  | `RaceTrack19CaveDirtDark` | 272,153 | 1 | _SecondaryTex (mask) | trackdo19 | trackdo19: RaceTrack19CLDs/CaveDirt |
|  | `LavaPit` | 264,324 | 2 | _MainTex | trackdo10, trackdo08 | trackdo08: FSNSeaStackTunnel/LavaGround; trackdo08: FSNightmareDraw/VolcanoLavaPool |
| grass | `RaceTrack19Grass` | 262,478 | 1 | _MainTex (mask) | trackdo19 | trackdo19: RaceTrack19CLDs/GrassCombo |
| grass | `RaceTrack19GrassRocks` | 262,478 | 1 | _SecondaryTex (mask) | trackdo19 | trackdo19: RaceTrack19CLDs/GrassCombo |
|  | `NBRock` | 260,577 | 5 | _MainTex | hubberknewdo, strunestone06mapdo, strunestone07mapdo | hubberknewdo: NewBerkFrontCliffs/SeaCliff02; hubberknewdo: NewBerkFrontCliffs/SeaCliff05 |
|  | `OutCastShardB` | 260,485 | 4 | _MainTex | stshipgraveyard01mapdo, shipgraveyarddo, underwatervanaheimdo | shipgraveyarddo: PfRockShardB/OutCastShardBMesh; stshipgraveyard01mapdo: PfRockShardB/OutCastShardBMesh |
|  | `DragonsIslandRockSurface` | 255,663 | 4 | _MainTex | hubdragonislanddo, underwatervanaheimdo, trackdo17 | hubdragonislanddo: HubDragonIslandDraw/CliffSide02; hubdragonislanddo: HubDragonIslandDraw/VolcanoEdge010 |
| grass | `ZipplebackIslandGrass` | 248,017 | 1 | _MainTex | zipplebackislanddo | zipplebackislanddo: ZipplebackIslandDraw/ZipplebackIsland_01; zipplebackislanddo: ZipplebackIslandDraw/ZipplebackIsland_03 |
|  | `BerkDockRockA` | 245,210 | 2 | _MainTex | berkdocksdo, berkdocksnightdo | berkdocksdo: BarkDockBayRocks1/BarkDockBayRocksA; berkdocksdo: BarkDockBayRocks1/BarkDockBayRocksB |
|  | `Track21MetalTrimDecor` | 239,448 | 1 | _MainTex | trackdo21 | trackdo21: MetalGrates/MetalTop03; trackdo21: MetalGrates/MetalGrate08 |
| grass | `HobblegruntIslandGrass` | 222,995 | 1 | _MainTex | hobblegruntislanddo | hobblegruntislanddo: PfHobblegruntIslandDraw/HobblegruntIslandRock05; hobblegruntislanddo: PfHobblegruntIslandDraw/HobblegruntIslandRock03 |
| grass | `VanaheimGrassA` | 218,538 | 2 | _MainTex, _MainTex (mask), _SecondaryTex (mask) | hubvanaheimdo, hubvanaheimnightdo | hubvanaheimdo: CliffRocks/VanaheimCliffRock18; hubvanaheimdo: CliffRocks/VanaheimCliffRock10 |
| grass | `MudrakerGrass` | 203,183 | 1 | _MainTex, _MainTex (mask), _SecondaryTex (mask) | mudrakerislanddo | mudrakerislanddo: MudrakerIslandDraw/MudrakerIslandDraw04Mesh; mudrakerislanddo: MudrakerIslandDraw/MudrakerIslandDraw01Mesh |
|  | `VanaheimCliffRockGreyB` | 197,719 | 2 | _MainTex, _MainTex (mask) | hubvanaheimnightdo, hubvanaheimdo | hubvanaheimdo: CliffRocks/VanaheimCliffRock18; hubvanaheimdo: CliffRocks/VanaheimCliffRock10 |
|  | `HTSand` | 196,792 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: LagoonArea/SwimmingBoundaryGround; hubtrainingdo: TrainingArea/Beach_02 |
|  | `HWNBCoralRockTile_Tex 03` | 193,968 | 2 | _MainTex | hubhiddenworldnbdo, hubhiddenworldnbintdo | hubhiddenworldnbdo: HWCrystalArea/CaveCoral_01 1; hubhiddenworldnbdo: HWCrystalArea/CaveCoral_02 |
|  | `StableBWIceBGWall` | 188,877 | 2 | _MainTex | valkahideoutintdo, dragonstablebewilderbeastintdo | dragonstablebewilderbeastintdo: NoCLD/BGGround; dragonstablebewilderbeastintdo: Ice/IceTop01 |
|  | `Track17RockLavaDark` | 188,357 | 2 | _MainTex | trackdo17, hubdreadfallracetrackdo | hubdreadfallracetrackdo: RaceTrack17DreadfallDraw/CaveEntrance; hubdreadfallracetrackdo: RaceTrack17DreadfallDraw/RockDark_04 |
|  | `Track18CliffRock` | 175,536 | 1 | _MainTex | trackdo18 | trackdo18: IceCanyon/RockDecor08; trackdo18: Cave/Rock01 |
|  | `SnowArcticIsland` | 174,674 | 1 | _MainTex | hubarctic01do | hubarctic01do: IslandPartC/IslandCliff08; hubarctic01do: IslandPartB/IslandCliff05 |
|  | `SchoolRock_03` | 160,543 | 2 | _MainTex | hubschooldo, hubschoolhiddenworlddo | hubschooldo: HubSchoolDrawUltra/Crater04; hubschooldo: HubSchoolDrawUltra/CraterCrack |
|  | `LavaFlowRed` | 158,813 | 2 | _MainTex | trackdo10, trackdo08 | trackdo08: FSNSeaStackTunnel/SeaStackTunnel; trackdo08: FSNightmareDraw/LavaFlows07 (1) |
|  | `Track01RockCliffs` | 154,145 | 1 | _MainTex | trackdo01 | trackdo01: RaceTrack01Draw/Track02Piece_015; trackdo01: RaceTrack01Draw/Track02Piece_06 |
|  | `HWCaveRockGlowIndia` | 150,496 | 1 | _MainTex | hubhiddenworlddo | hubhiddenworlddo: RockGlow/RockGlow_12; hubhiddenworlddo: CavePortal/CavePortalMesh |
|  | `Track15ArcticCliffRock` | 142,043 | 1 | _MainTex | trackdo15 | trackdo15: Track15Draw/Rock04; trackdo15: Track15Draw/Rock02 |
| grass | `TradewindIslandGrassTex` | 140,915 | 2 | _MainTex | hubtradewindislanddo, stsandbuster02mapdo | hubtradewindislanddo: PfTradewindIslandDraw/CliffRock15; hubtradewindislanddo: PfTradewindIslandDraw/CliffRock03 |
|  | `HWNBFungusBaseTexA` | 136,026 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCrystalArea/CaveFungus_08; hubhiddenworldnbdo: HWCoralArea/FungusBG_01 |
|  | `RaceTrack19CliffRock` | 133,801 | 1 | _MainTex | trackdo19 | trackdo19: RaceTrack19CLDs/Cliffrock04; trackdo19: RaceTrack19CLDs/Cliffrock06 |
|  | `ArmorWingRock03` | 133,226 | 1 | _MainTex | armorwingislanddo | armorwingislanddo: ArmorWingIslandDraw/ArmorWingOutcropping01; armorwingislanddo: ArmorWingIslandDraw/ArmorWingOutcropping05 |
|  | `Track15ArcticSnow` | 132,547 | 1 | _MainTex | trackdo15 | trackdo15: Track15Draw/Snow04; trackdo15: Track15Draw/Snow06 |
|  | `ArmorWingRock01` | 128,385 | 1 | _MainTex, _SecondaryTex (mask) | armorwingislanddo | armorwingislanddo: ArmorWingIslandDraw/ArmorWingOutcropping02; armorwingislanddo: ArmorWingIslandDraw/ArmorWingOutcropping01 |
|  | `STZipplebackRock01` | 123,304 | 2 | _MainTex | stcurseofhgmap02do, stzipplewraith01mapdo | stcurseofhgmap02do: STZipplebackIslandDraw/RockWall_02; stcurseofhgmap02do: STZipplebackIslandDraw/RockWall_03 |
|  | `RaceTrack19Rock` | 123,210 | 1 | _MainTex | trackdo19 | trackdo19: RaceTrack19CLDs/RockTop02; trackdo19: RaceTrack19CLDs/CliffRock02 |
|  | `HiddenWorldCaveRockA` | 122,105 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCrystalArea/CaveRock_028; hubhiddenworldnbdo: HWCoralArea/CaveRock_034 |
|  | `Track20WarlordShip02_D02` | 117,080 | 1 | _MainTex | trackdo20 | trackdo20: Ships/Ship06; trackdo20: Ships/Ship07 |
|  | `SnowArcticA` | 115,285 | 3 | _MainTex | hubtrainingdo, hubarctic01do, hubarcticintdo | hubarctic01do: IceGlacierArea/GlacierArea03; hubarctic01do: IceGlacierArea/Glacier01 |
|  | `BerkSand` | 113,687 | 6 | _MainTex | hubberkdo, hublookoutdo, berkdocksdo | hobblegruntislanddo: PfDragonEggNest/EggNestMesh; berkdocksdo: BerkDocksDraw/Beach02 |
|  | `SCIceGlacier` | 112,957 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: ScuttleclawIslandDraw/IceFlow_01; scuttleclawislanddo: ScuttleclawIslandDraw/IceFlow_05 |
|  | `RaceTrack19CaveRock` | 110,160 | 1 | _MainTex | trackdo19 | trackdo19: RaceTrack19CLDs/CaveRocks04; trackdo19: RaceTrack19CLDs/CaveRocks03 |
|  | `VanaheimStoneA` | 108,924 | 2 | _MainTex, _MainTex (mask) | hubvanaheimdo, hubvanaheimnightdo | hubvanaheimdo: IslandRibs/VanaheimSpearRocks02; hubvanaheimdo: IslandRibs/VanaheimSpearRocks01 |
|  | `HiddenWorldCaveRockAGlow` | 106,966 | 2 | _MainTex | hubhiddenworldnbdo, hubhiddenworldnbintdo | hubhiddenworldnbdo: NonMemberArea/NonMemberGlowRock01; hubhiddenworldnbdo: NonMemberArea/NonMemberGlowRock02 |
|  | `Track17DriedLava` | 106,152 | 1 | _MainTex | trackdo17 | trackdo17: LavaFlow/LavaFlowDark_04; trackdo17: LavaFlow/LavaFlowDark_012 |
|  | `TrackHWShelfFungusGrowth` | 105,764 | 1 | _MainTex | trackdo14 | trackdo14: ShelfFungusNoCLD/HWShelfFungus01; trackdo14: ShelfFungusNoCLD/HWShelfFungus08 |
|  | `TrackHWCaveRock` | 101,849 | 1 | _MainTex | trackdo14 | trackdo14: TrackCoral/Rocks07; trackdo14: TrackCoral/Rocks05 |
|  | `CenoteIslandRockSurface` | 99,933 | 1 | _MainTex | hubcenotedo | hubcenotedo: HubCenoteIslandDraw/HubCenoteTop03; hubcenotedo: HubCenoteIslandDraw/HubCenoteTop01 |
| moss | `DeathSongIslandRockMoss` | 98,240 | 1 | _MainTex | hubdeathsongislanddo | hubdeathsongislanddo: HubDeathsongIslandDraw/RockPillarsB; hubdeathsongislanddo: HubDeathsongIslandDraw/RockPillarsE |
|  | `DarkDeepDirtDark` | 95,380 | 1 | _MainTex | darkdeepdo | darkdeepdo: Cave/CaveFloor; darkdeepdo: DarkDeepIslandDraw/Dirt01 |
|  | `Track18WoodWallA` | 93,911 | 1 | _MainTex | trackdo18 | trackdo18: GreatHall/GreatHallFloor; trackdo18: GreatHall/GreatHallWallsWood |
|  | `Track15ArcticIcePlates` | 92,701 | 1 | _MainTex | trackdo15 | trackdo15: IceNoCLD/IceFragments02; trackdo15: IceNoCLD/IceFragments03 |
|  | `SchoolRock_05` | 87,255 | 3 | _MainTex | hubschooldo, hubschoolhiddenworlddo, hublookoutdo | hublookoutdo: ExteriorRock/BorderCliff02; hublookoutdo: ExteriorRock/BorderCliff01 |
|  | `Track17RockLavaCoral` | 86,441 | 2 | _MainTex | trackdo17, hubdreadfallracetrackdo | hubdreadfallracetrackdo: RaceTrack17DreadfallDraw/RockLavaCoral5; hubdreadfallracetrackdo: RaceTrack17DreadfallDraw/RockLavaCoral_01 |
|  | `ArmorWingRockFloor01` | 85,939 | 1 | _MainTex | armorwingislanddo | armorwingislanddo: ArmorWingIslandDraw/ArmorWingOutcropping01; armorwingislanddo: ArmorWingIslandDraw/ArmorWingOutcropping02 |
|  | `ArcticCliffRockRaceTrack03` | 84,847 | 1 | _MainTex | trackdo03 | trackdo03: RaceTrack03Draw/RaceTrack03Piece011; trackdo03: RaceTrack03Draw/RaceTrack03Piece06 |
|  | `DarkDeepRockA` | 83,851 | 1 | _MainTex, _MainTex (mask) | darkdeepdo | darkdeepdo: DarkDeepIslandDraw/Rocktop01; darkdeepdo: DarkDeepIslandDraw/CliffRock06 |
|  | `HWPortalCliffRockTex` | 82,985 | 3 | _MainTex | hubschooldo, hubschoolhiddenworlddo, hubhiddenworlddo | hubhiddenworlddo: CenterPillar/CenterHole02; hubhiddenworlddo: CenterPillar/CenterHole01 |
| grass | `STZGrass` | 81,168 | 2 | _MainTex | stcurseofhgmap02do, stzipplewraith01mapdo | stcurseofhgmap02do: STZipplebackIslandDraw/RockWall_01; stcurseofhgmap02do: STZipplebackIslandDraw/RockWall_02 |
|  | `SchoolRockCliffs` | 77,017 | 2 | _MainTex | hubschoolhiddenworlddo, hubschooldo | hubschooldo: InnerGroup/InteriorOutcropping04; hubschooldo: InnerGroup/HatcheryCave |
|  | `BerkDockRockCliffs` | 74,648 | 2 | _MainTex | berkdocksdo, berkdocksnightdo | berkdocksdo: BarkDockBayRocks1/BarkDockBayRocksC; berkdocksdo: BarkDockBayRocks1/BarkDockBayRocksF |
|  | `Track18StoneDecor` | 71,752 | 1 | _MainTex | trackdo18 | trackdo18: IceCanyon/RuinsDecor09; trackdo18: Cave/RuinsDecor014 |
|  | `DragonsIslandRock` | 69,130 | 3 | _MainTex | hubauctionislandvanaheimdo, hubauctionislanddo, glacierislanddo | glacierislanddo: HubAuctionIslandDraw/AuctionSiteRocks; hubauctionislanddo: HubAuctionIslandDraw/RockCliffs05 |
|  | `BerkDirt` | 62,631 | 5 | _MainTex, _SecondaryTex (mask) | hubberkdo, berkdocksdo, berkdocksnightdo | berkdocksdo: BerkDocksDraw/BerkPaths; berkdocksdo: BerkDocksDraw/BerkPathsPlatform |
|  | `Track21WarlordWoodDecorDetails` | 61,849 | 1 | _MainTex | trackdo21 | trackdo21: WarlordBasDecor/WarlordDock01; trackdo21: WarlordBasDecor/WarlordDock02 |
|  | `CaveRockC` | 61,681 | 7 | _MainTex | creditsdo, berkcavesdo, dragonhunterbasedo | strunestone06mapdo: CaveRockB/CaveRockBMesh; stthawfest03mapdo: CaveRockB/CaveRockBMesh |
| grass | `WildernessGrass` | 61,226 | 1 | _MainTex | hubwilderness01do | hubwilderness01do: Grass/Grass_04; hubwilderness01do: Grass/Grass_03 |
|  | `HWCaveRock` | 58,140 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: Room_Climb/BottomClimbRoom; hubhiddenworldnbintdo: Room_FlightArea/CaveRockEntranceWaterBase |
|  | `Track17ScoriaRock` | 57,014 | 2 | _MainTex | trackdo17, hubdreadfallracetrackdo | hubdreadfallracetrackdo: Scoria/PfRaceTrack17Scoria; trackdo17: _Objects/PfRaceTrack17Scoria_01 (9) |
|  | `TitanSnow` | 54,274 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandExt/TitanIsland02; titanislanddo: TitanIslandExt/TitanIsland01 |
|  | `RaceTrack19Shale_Albedo` | 52,463 | 1 | _MainTex | trackdo19 | trackdo19: RaceTrack19CLDs/Shale19; trackdo19: RaceTrack19CLDs/Shale8 |
|  | `TrackHWWetRock` | 50,933 | 1 | _MainTex | trackdo14 | trackdo14: TrackHW/Rocks01; trackdo14: TrackHW/RockSpires |
|  | `SchoolSand` | 50,499 | 2 | _MainTex | hubschoolhiddenworlddo, hubschooldo | hubschooldo: HubSchoolHWPortal/SandBottom01; hubschooldo: InnerGroup/Beach01 |
|  | `WildernessRockDark` | 48,493 | 1 | _MainTex | hubwilderness01do | hubwilderness01do: DarkRock/DarkRock_04; hubwilderness01do: DarkRock/DarkRock_09 |
|  | `HTRockCliffs04` | 44,948 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: BGMoiuntains/CliffsBG01; hubtrainingdo: BGMoiuntains/CliffsBG04 |
|  | `ThawfestTrackCliffRock` | 44,895 | 1 | _MainTex | trackdo16 | trackdo16: Track16Draw/GreyRock012; trackdo16: Track16Draw/GreyRocks01 |
|  | `RaceTrack03IcePlates` | 44,675 | 1 | _MainTex | trackdo03 | trackdo03: RaceTrack03Draw/IcePlates03; trackdo03: RaceTrack03Draw/IcePlates02 |
|  | `FSWhisperingDeathDirt` | 42,928 | 2 | _MainTex | berkcavesdo, hubarctic01do | berkcavesdo: DirtPaths/DirtPath08; berkcavesdo: GlowingAlgae/DirtPath014 |
|  | `HWNBDWShelfFungusGrowthTexA` | 42,763 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCoralArea/HWNBShelfFungus01; hubhiddenworldnbdo: HWCoralArea/HWNBShelfFungus02 |
|  | `HatcheryStoneFloor` | 41,000 | 4 | _MainTex | targetpracticedo, greathallschoolintdamageddo, greathallschoolintdo | targetpracticedo: TPDungeon/Floor; greathallschoolintdamageddo: GreatHallSchoolINTDraw/FloorMain |
|  | `FinishLineTower` | 40,525 | 24 | _MainTex | trackdo20, trackdo18, trackdo10 | hubdreadfallracetrackdo: PfFinishLine_Track17/TowerBottom02; hubdreadfallracetrackdo: PfFinishLine_Track17/TowerBottom01 |
|  | `WreckedShips` | 38,883 | 5 | _MainTex | stshipgraveyard01mapdo, trackdo20, shipgraveyarddo | shipgraveyarddo: WreckedShipD/WreckedShipDMesh; stshipgraveyard01mapdo: WreckedShipD/WreckedShipDMesh |
|  | `HWNBCaveRockGlow` | 38,781 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: NonMemberArea/NonMemberGlowRock05; hubhiddenworldnbdo: NonMemberArea/NonMemberPillar02 |
|  | `RemoteIslandRockTex` | 38,002 | 2 | _MainTex | stremoteisland01mapdo, openoceanremotedo | openoceanremotedo: PfRemoteSeastackA_06/RemoteIslandSeastackRockAMesh; openoceanremotedo: PfRemoteSeastackA_05/RemoteIslandSeastackRockAMesh |
|  | `Track21WoodDecor` | 36,322 | 1 | _MainTex | trackdo21 | trackdo21: Outside/WoodBridge01; trackdo21: WarlordBasDecor/Bridge01 |
|  | `RaceTrack19Scoria_Albedo` | 36,178 | 1 | _MainTex | trackdo19 | trackdo19: RaceTrack19CLDs/CaveScoria07; trackdo19: RaceTrack19CLDs/CaveScoria08 |
|  | `TPConcrete01` | 36,088 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPArena/TerrainFloor |
|  | `DarkDeepCaveDirt` | 35,742 | 1 | _MainTex (mask), _SecondaryTex (mask) | darkdeepcavesdo | darkdeepcavesdo: DirtPaths/DirtPath05; darkdeepcavesdo: DirtPaths/DirtPath04 |
|  | `MudrakerScoriaRock` | 34,923 | 1 | _MainTex | mudrakerislanddo | mudrakerislanddo: _Objects/PfMudrakerRockScoria_01 (44); mudrakerislanddo: _Objects/PfMudrakerRockScoria_01 (28) |
|  | `DarkDeepCaveDirtDark` | 34,134 | 1 | _SecondaryTex (mask) | darkdeepcavesdo | darkdeepcavesdo: DirtPaths/DirtPath05; darkdeepcavesdo: DirtPaths/DirtPath04 |
|  | `ReaperShip04` | 33,625 | 3 | _MainTex | stshipgraveyard01mapdo, trackdo20, shipgraveyarddo | shipgraveyarddo: AvatarMarker_Out/SinkingShipMesh; stshipgraveyard01mapdo: ReaperShip/ReaperShipMesh |
|  | `Track17DriedLavaCrust` | 32,980 | 2 | _MainTex | trackdo17, hubdreadfallracetrackdo | hubdreadfallracetrackdo: RaceTrack17DreadfallDraw/LavaRocksCrust; trackdo17: RaceTrack17DreadfallDraw/LavaRocksCrust |
|  | `Track20WarlordShip03_D02` | 31,478 | 1 | _MainTex | trackdo20 | trackdo20: Ships/ShipCenter; trackdo20: Ships/Ship01 |
|  | `FSDNIceWallA 1` | 30,835 | 2 | _MainTex | glacierislanddo, trackdo11 | glacierislanddo: PfFSDNIslandA/IceTunnel02; glacierislanddo: PfFSDNIslandA/IceTunnel01 |
|  | `TrackHWCoralRock` | 30,419 | 1 | _MainTex | trackdo14 | trackdo14: TrackCoral/RockCoral02; trackdo14: TrackCoral/RockCoral01 |
|  | `ScaryRockGround` | 30,264 | 2 | _MainTex | stshipgraveyard01mapdo, shipgraveyarddo | shipgraveyarddo: RockDragonBody/DivingBellWeight02; stshipgraveyard01mapdo: RockDragonBody/RockDragonBodyMesh |
|  | `TitanIcePlates` | 30,248 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandExt/IceFlow_01; titanislanddo: TitanIslandExt/IceFlow_05 |
|  | `MazeBorkFloor` | 30,183 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkRoomPuzzleFloor_Sharp/Floor; mazethawfestdo: PfMazeBorkRoomDecorBoulder/Floor |
|  | `IcePlates` | 29,592 | 3 | _MainTex | hubtrainingdo, hubarctic01do, hubarcticintdo | hubarctic01do: IslandPartA/IcePlates02; hubarctic01do: IceGlacierArea/IcePlates04 |
|  | `Track18VikingStatueSnowMan` | 29,277 | 1 | _MainTex | trackdo18 | trackdo18: IceCanyon/VikingSnowman02; trackdo18: IceCanyon/VikingSnowman01 |
|  | `MazeBWIceBGWall01` | 27,817 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: NoCLD_BWCave/NoCLD_BWGround; mazesnoggletogdo: NoCLDIce/IceShard02 |
|  | `SchoolDirt` | 27,629 | 2 | _SecondaryTex (mask) | hubschoolhiddenworlddo, hubschooldo | hubschooldo: InnerGroup/InteriorTerrain_03Top; hubschooldo: InnerGroup/InteriorTerrain_02 |
| grass | `ThawfestTrackGrass` | 27,285 | 1 | _MainTex | trackdo16 | trackdo16: Track16Draw/Grass02; trackdo16: Track16Draw/Grass03 |
|  | `WildernessRockCliffs` | 27,066 | 1 | _MainTex, _MainTex (mask), _SecondaryTex (mask) | hubwilderness01do | hubwilderness01do: CliffRock/CliffRock_04; hubwilderness01do: DragonHead/DragonBack1 |
|  | `ZipplebackIslandPumiceRockTex` | 26,103 | 1 | _MainTex | zipplebackislanddo | zipplebackislanddo: _Objects/PfZipplebackIslandPumiceRock_06; zipplebackislanddo: _Objects/PfZipplebackIslandPumiceRock_08 |
| grass | `TrackHWTerrainGrass_Alpha` | 24,869 | 1 | _MainTex | trackdo14 | trackdo14: NoCLD/Bushes11; trackdo14: NoCLD/Bushes09 |
|  | `TitanCliffRockA` | 24,836 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandExt/TitanIsland02; titanislanddo: TitanIslandExt/TitanIsland01 |
|  | `HWCaveRockNormal` | 24,433 | 1 | _MainTex | hubhiddenworlddo | hubhiddenworlddo: HubHiddenWorldDraw/CenterRockDecor08; hubhiddenworlddo: HubHiddenWorldDraw/HWRockDecor_03 |
|  | `TrackHWCaveRockGlowA` | 23,769 | 1 | _MainTex | trackdo14 | trackdo14: TunnelArea/Tunnel; trackdo14: TrackHW/RockBlueGlow01 |
|  | `TradewindIslandCliffRockTex` | 22,932 | 2 | _MainTex | hubtradewindislanddo, stsandbuster02mapdo | hubtradewindislanddo: PfTradewindIslandDraw/CliffRock15; hubtradewindislanddo: PfTradewindIslandArchway_10/Rock |
|  | `KrayfinShellTop` | 22,779 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonBellyMesh01; underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonBellyMesh02 |
| grass | `DEGrass` | 22,677 | 1 | _MainTex, _MainTex (mask) | hubdragonsedgedo | hubdragonsedgedo: DESeaStackE/DESeaStackEMesh; hubdragonsedgedo: DragonsEdgeDraw/DragonsEdgeCenterMesh |
|  | `SCSnow` | 22,525 | 1 | _MainTex, _MainTex (mask) | scuttleclawislanddo | scuttleclawislanddo: ScuttleclawTerrainCover/ScuttleclawTerrainCoverMesh; scuttleclawislanddo: ScuttleclawIslandDraw/IceOutcropping_06 |
|  | `FarmDFBGRockATex` | 22,375 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: PfFarmDFBGRockA (8)/FarmDFBGRockAMesh; farmingdreadfalldo: PfFarmDFBGRockA (6)/FarmDFBGRockAMesh |
|  | `VanaheimSeastackRock` | 22,111 | 2 | _MainTex, _MainTex (mask) | hubvanaheimdo, hubvanaheimnightdo | hubvanaheimdo: SeastacksGroup/SeaStackCombo02; hubvanaheimdo: SeastacksGroup/SeaStackComboElder |
| moss | `FTUEMossRock` | 22,107 | 1 | _MainTex | hubftuedo | hubftuedo: HubFTUEDraw/RockWalls04; hubftuedo: HubFTUEDraw/RockPillar08 |
|  | `FarmThawfestGraniteRockTex` | 21,986 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: _Objects/PfFarmThawfestGraniteRock_15; farmingthawfestdo: _Objects/PfFarmThawfestGraniteRock_14 |
|  | `MazeBorkWallStone` | 21,920 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkRoomPuzzleLG_Tidal/FloorBG; mazethawfestdo: PfMazeBorkRoomPuzzleLG_Boulder/FloorBG |
|  | `PirateQueenShipDeck` | 21,886 | 2 | _MainTex | piratequeenshipdo, openoceanvanaheimdo | openoceanvanaheimdo: Decks/DeckMain; openoceanvanaheimdo: Decks/DeckBoiler |
|  | `HWCoralCaveRock` | 20,960 | 2 | _MainTex | hubhiddenworlddo, hubhiddenworldnbdo | hubhiddenworlddo: CenterPillar/CenterRockDecor02; hubhiddenworlddo: CavePlatforms/Platforms05 |
|  | `FSGronckleRock04Combo` | 20,877 | 2 | _MainTex | trackdo06, trackdo07 | trackdo06: RTGronckleBasalt01/FallingBasalt; trackdo06: RTGronckle_90Easy/RTGronckle_90EasyMesh |
|  | `SignArrow` | 20,147 | 23 | _MainTex | trackdo03, trackdo17, trackdo04 | strunestone03mapdo: PfSignArrow_Racing02/ArrowMesh; strunestone06mapdo: PfSignArrow_Racing02/ArrowMesh |
| grass | `FarmDFGrassDeadEdge` | 19,919 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: DreadfallFarmDraw/GrassTop01; farmingdreadfalldo: DreadfallFarmDraw/GrassTop04 |
|  | `StableBWIceBlastTex` | 19,582 | 2 | _MainTex | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: Ice/IceShards01; dragonstablebewilderbeastintdo: Ice/IceBlast01 |
|  | `HTRockCliffs03` | 19,405 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: LagoonArea/LagoonRock01; hubtrainingdo: BGMoiuntains/CliffEdge05 |
|  | `TargetRock_01` | 19,373 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPArena/ArenaWalls |
|  | `RTDreadfallVikingHeadC` | 19,007 | 2 | _MainTex | trackdo12, trackdo13 | trackdo12: PfRTDreadfallStatueB/RTDreadfallStatueBMesh; trackdo13: PfRTDreadfallStatueB/RTDreadfallStatueBMesh |
|  | `NBWoodenWalkway` | 18,497 | 5 | _MainTex | hubberknewdo, strunestone06mapdo, strunestone07mapdo | hubberknewdo: NewBerkIslandDecor/NBWalkway_02; hubberknewdo: NewBerkIslandDecor/NBWalkway_01 |
|  | `DEDirt` | 18,340 | 1 | _MainTex, _SecondaryTex (mask) | hubdragonsedgedo | hubdragonsedgedo: DragonsEdgeDraw/DragonsEdgeCenterMesh; hubdragonsedgedo: DragonsEdgeDraw/DragonsEdgeRightMesh |
|  | `SchoolRock_02Dark` | 18,332 | 1 | _MainTex | hublookoutdo | hublookoutdo: ExteriorRock/ExtRock02; hublookoutdo: ExteriorRock/ExtRock01 |
|  | `ThawfestTrackStonePillar` | 18,246 | 1 | _MainTex | trackdo16 | trackdo16: Track16Draw/Pillar03; trackdo16: Track16Draw/Pillar01 |
|  | `DarkDeepLava` | 17,895 | 3 | _MainTex | darkdeepdo, hatcheryintdm, hatcheryintdo | darkdeepdo: Lava/LavaPool02; darkdeepdo: Lava/LavaPool05 |
|  | `WarlordIslandWoodDecorDetails` | 17,808 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: Docks/Dock05; hubwarlordislanddo: Docks/Dock06 |
|  | `SnowRock` | 17,411 | 2 | _MainTex | glacierislanddo, trackdo11 | glacierislanddo: PfFSDeadlyNadderDraw/IslandMain; glacierislanddo: PfFSDNIslandA/Island01 |
|  | `Track18RacingTowers01` | 17,221 | 1 | _MainTex | trackdo18 | trackdo18: IceCanyon/DecorDragonStaute; trackdo18: IceCanyon/DecorDragonStaute1 |
|  | `AWBasaltRubble` | 17,190 | 1 | _MainTex (mask) | armorwingislanddo | armorwingislanddo: ArmorWingTerrainCover/ArmorWingTerrainCoverMesh |
|  | `WarlordIslandShale` | 16,869 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: PfWarlordIslandShale_20/WarlordIslandShaleMesh; hubwarlordislanddo: PfWarlordIslandShale_19/WarlordIslandShaleMesh |
|  | `SnowCliffRockA` | 16,765 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: Ruins/WaterBottomCLD; hubarcticintdo: IceCavernsA/CavernRock01 |
|  | `RaceTrack19CliffCaveRock` | 16,653 | 1 | _MainTex | trackdo19 | trackdo19: RaceTrack19CLDs/CaveTop; trackdo19: RaceTrack19CLDs/CaveWalls01 |
|  | `STCaveShardA` | 16,164 | 1 | _MainTex | openoceanwarlorddo | openoceanwarlorddo: PfSTCaveRockShardA (8)/STCaveRockShardAMesh; openoceanwarlorddo: PfSTCaveRockShardA (4)/STCaveRockShardAMesh |
|  | `ZipplebackIslandScoriaRock` | 16,029 | 1 | _MainTex | zipplebackislanddo | zipplebackislanddo: _Objects/PfZipplebackIslandScoriaRock_03; zipplebackislanddo: _Objects/PfZipplebackIslandScoriaRock_05 (6) |
|  | `DWKrayfinSkeletonSpikes` | 15,861 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonSpikesMesh01; underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonSpikesMesh03 |
|  | `TPWoodPlatform` | 15,770 | 3 | _MainTex | targetpracticedo, mazethawfestdo, hublookoutdo | hublookoutdo: LookoutCraneNormal/Platform; mazethawfestdo: PfTPRampWoodA/TPRampWoodAMesh |
|  | `FTUEDirt` | 15,563 | 1 | _MainTex | hubftuedo | hubftuedo: HubFTUEDraw/CavernDirt01; hubftuedo: HubFTUEDraw/Dirt01 |
|  | `HHDirt` | 15,297 | 2 | _MainTex | nightlightmazedo, hauntedhousedo | hauntedhousedo: FakeWallMaze/MazeFloor; hauntedhousedo: TerrorRoom/TerrorDirtFloor |
|  | `NBDirtySnow` | 15,280 | 1 | _MainTex | hubberknewdo | hubberknewdo: NewBerkBackCliffs/BGCliffs03; hubberknewdo: NewBerkBackCliffs/BGCliffs012 |
|  | `DragonIslandDirt` | 14,275 | 3 | _MainTex | hubdragonislandintdo, dragonstabledreadfallintdo, hubdragonislanddo | dragonstabledreadfallintdo: Platforms/RocksPlatform01; dragonstabledreadfallintdo: DecorProps/Platform040 |
|  | `MazeDFFloor` | 14,117 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeDFRoomFloor/Floor; mazedreadfalldo: MazeDFHub/FloorHub |
|  | `HWNBCrystalShardColorTex` | 14,037 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: FlightAreaPillars/CrystalShards03; hubhiddenworldnbintdo: FlightAreaPillars/CrystalShards02 |
|  | `WildernessRock` | 13,884 | 1 | _MainTex, _MainTex (mask) | hubwilderness01do | hubwilderness01do: HubWildernessDecor/RiverBed01; hubwilderness01do: HubWildernessDecor/RiverBed02 |
| moss | `StableBWMoss` | 13,866 | 2 | _SecondaryTex (mask) | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: Masks/MaskPaths; dragonstablebewilderbeastintdo: Masks/MaskStoneFloor |
|  | `SCIce02` | 13,760 | 1 | _SecondaryTex (mask) | scuttleclawislanddo | scuttleclawislanddo: ScuttleclawTerrainCover/ScuttleclawTerrainCoverMesh |
|  | `WarlordIslandStoneWall` | 13,377 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: HubWarlordIslandDraw/Arena03; hubwarlordislanddo: HubWarlordIslandDraw/Pillar018 |
|  | `DragonsIslandRockEdge` | 13,224 | 1 | _MainTex | hubdragonislanddo | hubdragonislanddo: HubDragonIslandDraw/CliffSide05; hubdragonislanddo: HubDragonIslandDraw/CliffSide06 |
|  | `HWNBCliffRockTex` | 13,147 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWEntrance/EntranceRocks06; hubhiddenworldnbdo: HWEntrance/EntranceRocks02 |
|  | `VanaheimDirtA` | 13,146 | 2 | _SecondaryTex (mask) | hubvanaheimdo, hubvanaheimnightdo | hubvanaheimdo: Graveyard/GraveMound01; hubvanaheimdo: Graveyard/GraveMound05 |
| moss | `ArcticMossRock` | 13,108 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: TropicalCavern/TropicalCavernRock08; hubarcticintdo: TropicalCavern/TropicalCavernRock06 |
|  | `FTUECliff` | 13,017 | 1 | _MainTex | hubftuedo | hubftuedo: NoCLD/BGRocksBottom; hubftuedo: NoCLD/MountainBG04 |
|  | `HTRockCliffs02` | 12,771 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: BGMoiuntains/CliffsBG05; hubtrainingdo: TrainingArea/Rocks01 |
|  | `KrayfinIslandRock` | 12,553 | 1 | _MainTex | piratequeenshipdo | piratequeenshipdo: Rocks/UnderwaterRocks01; piratequeenshipdo: INTDecor/IntRocks01 |
|  | `CaveRockCAlbedo` | 12,425 | 2 | _MainTex | dragonstableamberintdo, hatcheryint02do | dragonstableamberintdo: CaveRocks/CaveBottom; dragonstableamberintdo: CaveRocks/Rock02 |
|  | `NBTreeBranch` | 12,244 | 4 | _MainTex | strunestone06mapdo, strunestone07mapdo, stcurseofhgmap01do | stcurseofhgmap01do: Trees/NBPineTreeLeaves04; stcurseofhgmap01do: Trees/NBPineTreeLeaves03 |
|  | `TitanIslandVolcanoRockA` | 11,731 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandInt/InnerRocks04; titanislanddo: TitanIslandInt/InnerRocks03 |
|  | `PirateQueenPaddleWheelColor` | 11,712 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: Paddlewheels/PirateQueenPaddleWheel_05; openoceanvanaheimdo: Paddlewheels/PirateQueenPaddleWheel_04 |
|  | `BerkWood` | 11,490 | 6 | _MainTex | hubberkdo, hublookoutdo, dragonhunterbasedo | dragonhunterbasedo: DragonHunterCaveDraw/Dock; dragonhunterbasedo: Catwalks/Catwalk01 |
|  | `MazeDFWallStone` | 11,475 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeDFRoomPuzzleLG/FloorBG; mazedreadfalldo: MazeDFRoomPuzzleSM/BGFloor |
|  | `MazeFloorWood` | 11,474 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: RoomD_IceChop/Floor; mazesnoggletogdo: SFX_MazeEntrance/Floor |
|  | `MudrakerDirt` | 11,356 | 1 | _SecondaryTex (mask) | mudrakerislanddo | mudrakerislanddo: MudrakerTerrainCover/MudrakerTerrainGrass |
|  | `DECliffRock` | 10,938 | 4 | _MainTex | hobblegruntislanddo, armorwingislanddo, openoceannightdo | armorwingislanddo: IslandRocksB/IslandRocksBMesh; hobblegruntislanddo: IslandRocksB/IslandRocksBMesh |
|  | `VanaheimUnderwaterRockEdge` | 10,769 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: BackArea/VolcanoEdge025; underwatervanaheimdo: BackArea/BackAreaRocks01 |
|  | `KrayfinShellIsland01` | 10,670 | 1 | _MainTex | piratequeenshipdo | piratequeenshipdo: KrayfinShell/Shell; piratequeenshipdo: KrayfinShell/ShellTop |
|  | `ZipplebackIslandCliffRock` | 10,650 | 1 | _MainTex | zipplebackislanddo | zipplebackislanddo: ZipplebackIslandDraw/ZipplebackIsland_03; zipplebackislanddo: ZipplebackIslandDraw/ZipplebackIsland_01 |
|  | `FarmThawfestShaleRockTex` | 10,413 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: _Objects/PfFarmThawfestShaleRock_11; farmingthawfestdo: _Objects/PfFarmThawfestShaleRock_13 |
|  | `IceBerg` | 10,036 | 2 | _MainTex | hubschooldo, hubschoolhiddenworlddo | hubschooldo: PfIceFishinghole/IceFishingHoleMesh; hubschoolhiddenworlddo: PfIceFishinghole/IceFishingHoleMesh |
|  | `WarlordSlavicShip04` | 9,897 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: PfWarlordIslandShipA_09/WarlordShipMesh; hubwarlordislanddo: PfWarlordIslandShipA_08/WarlordShipMesh |
|  | `STGlacierIceGnd` | 9,431 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Head_J/Nose_R_J; snoggletogmazedo: PlatformRoom/PlatformRoomBottom |
|  | `MudrakerRock02` | 9,347 | 1 | _MainTex | mudrakerislanddo | mudrakerislanddo: PfMudrakerIslandHoleRockLG_04/Rock; mudrakerislanddo: PfMudrakerIslandHoleRockLG_03/Rock |
|  | `HWNBHotMudTex` | 9,073 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: Room_CubePuzzle/HotMudRoom; hubhiddenworldnbintdo: TransferTunnels/HotMudEntrance |
|  | `TPDecorDungeonALarge` | 8,937 | 1 | _MainTex | targetpracticedo | targetpracticedo: PfTPHallwayA/Floor; targetpracticedo: TPDungeon/Pillars |
|  | `DragonIslandDriedLava` | 8,911 | 1 | _MainTex | hubdragonislanddo | hubdragonislanddo: Decor/DriedLava4_NoNav; hubdragonislanddo: Decor/DriedLava1 |
|  | `DragonsIslandCaveRock` | 8,884 | 1 | _MainTex | hubdragonislandintdo | hubdragonislandintdo: HubDragonIslandINTDraw/Holes; hubdragonislandintdo: HubDragonIslandINTDraw/PathOverlook |
| moss | `Floor02Moss` | 8,861 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: CenoteINTWaterRoom/WaterRoomFloor; hubcenoteint01do: CenoteINTMemoryRoomCavern/MemoryRoomCavernFloor |
|  | `DarkDeepScoriaRock` | 8,808 | 2 | _MainTex | darkdeepdo, darkdeepcavesdo | darkdeepcavesdo: ScoriaRocks/CaveScoriaRock03; darkdeepcavesdo: PfDarkDeepCaveBlocker/DarkDeepCaveBlockerMesh |
|  | `ReaperFloor` | 8,772 | 3 | _MainTex | auctionshipintdo, reaperintdo, sinkingboatintdo | auctionshipintdo: DCReaperFloor/DCReaperFloorMesh; auctionshipintdo: DCReaperEnd/Floor |
|  | `SunkenShip` | 8,701 | 3 | _MainTex | shipgraveyarddo, underwatervanaheimdo, piratequeenshipdo | piratequeenshipdo: INTDecor/SunkenShipBackMesh; piratequeenshipdo: INTDecor/SunkenShipFrontMesh |
|  | `RTDreadfallVikingHeadEntrance` | 8,366 | 2 | _MainTex | trackdo13, trackdo12 | trackdo12: PfRTDreadfallStatueA/RTDreadfallStatueAMesh; trackdo13: DecorProps/VikingHeadEntranceStatue01 |
|  | `StableBWDirtPath` | 8,362 | 2 | _MainTex (mask) | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: Masks/MaskPaths; valkahideoutintdo: Masks/MaskPaths |
|  | `BerkCliffRockTestB_COLOR` | 8,221 | 4 | _MainTex | hubdragonsedgedo, strunestone06mapdo, strunestone03mapdo | strunestone03mapdo: PfDERockA/DragonsEdgeRockAMesh; strunestone06mapdo: PfDERockA/DragonsEdgeRockAMesh |
|  | `ArcticCliffRock` | 8,193 | 1 | _MainTex | hubarctic01do | hubarctic01do: CraterArea/Crater; hubarctic01do: CraterArea/CraterRocks |
|  | `DarkDeepDirt02` | 8,048 | 1 | _SecondaryTex (mask) | darkdeepdo | darkdeepdo: DarkDeepTerrainCover/DarkDeepTerrainCoverMesh |
|  | `EruptodonIslandRock` | 7,938 | 1 | _MainTex | huberuptodonislanddo | huberuptodonislanddo: HubEruptodonIslandDraw/IslandRock01; huberuptodonislanddo: HubEruptodonIslandDraw/IslandRock03 |
|  | `HobblegruntRockCliffs` | 7,838 | 1 | _MainTex | hobblegruntislanddo | hobblegruntislanddo: PfHobblegruntIslandDraw/HobblegruntIslandRock04; hobblegruntislanddo: PfHobblegruntIslandDraw/HobblegruntIslandRock05 |
|  | `TitanDirt` | 7,794 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandExt/DirtPath; titanislanddo: TitanIslandInt/Floor |
|  | `IceBlast01WetAlpha` | 7,736 | 2 | _MainTex | berkdocksdo, berkdocksnightdo | berkdocksdo: IceBlastWide/IceBlastWideMesh; berkdocksnightdo: IceBlastWide/IceBlastWideMesh |
|  | `PirateQueenMetal` | 7,534 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/MetalPontoons; openoceanvanaheimdo: PirateQueenShip/MainPonToon |
| moss | `StableBWRockMoss` | 7,041 | 2 | _MainTex | valkahideoutintdo, dragonstablebewilderbeastintdo | dragonstablebewilderbeastintdo: StableBewilderbeastDraw/MossRocks04; dragonstablebewilderbeastintdo: StableBewilderbeastDraw/RockEdge01 |
|  | `DWVanaheimSkull` | 7,008 | 2 | _MainTex | hubvanaheimdo, hubvanaheimnightdo | hubvanaheimdo: Skull/VanaheimSkullMesh; hubvanaheimnightdo: Skull/VanaheimSkullMesh |
|  | `IceRockA` | 6,940 | 1 | _MainTex | hubarctic01do | hubarctic01do: IslandPartA/Volcano; hubarctic01do: CraterArea/Crater |
|  | `FarmDFGneissTex` | 6,775 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: Rocks/FarmDFRocks07; farmingdreadfalldo: Rocks/FarmDFRocks08 |
|  | `FarmThawfestStoneTrimA` | 6,752 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Decor/StoneTopEdge_Right; farmingthawfestdo: Decor/StoneTopEdge_Left |
|  | `RTDreadfallVikingHeadB` | 6,622 | 2 | _MainTex | trackdo12, trackdo13 | trackdo12: PfRTDreadfallStatueC/RTDreadfallStatueCMesh; trackdo12: PfRTDreadfallStatueD/RTDreadfallStatueDMesh02 |
|  | `PirateQueenShipBoilerColor` | 6,392 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/PirateQueenShipBoiler; piratequeenshipdo: PirateQueenShip/PirateQueenShipBoiler |
|  | `ReaperShip02` | 6,252 | 1 | _MainTex | stshipgraveyard01mapdo | stshipgraveyard01mapdo: ReaperShip/ReaperShipMesh |
|  | `Track21WarlordDoor` | 6,196 | 1 | _MainTex | trackdo21 | trackdo21: MetalGrates/ArenaGateDoor09; trackdo21: MetalGrates/ArenaGateDoor08 |
|  | `STSnowArcticA` | 6,097 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Wing03_L_J/Wing04_L_J; snoggletogmazedo: FakeWallMaze/FWMFloor |
|  | `Track18GreatHallCollums` | 6,097 | 1 | _MainTex | trackdo18 | trackdo18: GreatHall/GreatHallPillars |
|  | `SMDirt` | 6,072 | 1 | _MainTex | mazespringdo | mazespringdo: FakeWallMaze/FWMFloor; mazespringdo: GyserRoom/DirtPathGeysers |
|  | `Bitmap2Material_3_Base_Color` | 5,905 | 2 | _MainTex | hubcenoteint01do, hubcenoteint02do | hubcenoteint01do: CenoteINTTreasureRoom/TreasureRoomRocks; hubcenoteint01do: CenoteINTWaterRoom/CCavernRockWall02 |
|  | `FarmThawfestWallStones` | 5,843 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Decor/StonesTop05; farmingthawfestdo: Decor/StonesTop06 |
|  | `SCVolcanicRock` | 5,811 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: ScuttleclawIslandDraw/TunnelRock |
|  | `DarkDeepDriedLava` | 5,743 | 2 | _MainTex | darkdeepdo, darkdeepcavesdo | darkdeepcavesdo: Lava/LavaFlow01; darkdeepcavesdo: Lava/LavaFlow04 |
|  | `FSDNSnowRockC` | 5,705 | 2 | _MainTex | glacierislanddo, trackdo11 | glacierislanddo: PfFSDNIslandA/IslandAMtn; glacierislanddo: PfFSDeadlyNadderDraw/Mtn |
|  | `HHCaveRock` | 5,665 | 2 | _MainTex | nightlightmazedo, hauntedhousedo | hauntedhousedo: FinaleRoom/FinaleRoomFloor; hauntedhousedo: GearRoom/GearsRoomMesh |
|  | `WarlordIslandMetalTrimDecor` | 5,656 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: Metal/MetalCageTop; hubwarlordislanddo: HubWarlordIslandDraw/GateGear |
|  | `CentoteINTDirt` | 5,603 | 2 | _MainTex | hubcenoteint01do, hubcenoteint02do | hubcenoteint01do: CenoteINT01LightTrapB/LightTrapBPath; hubcenoteint01do: CenoteINT01LightTrapC/LightTrapCPath |
|  | `HWNBCoralGroundTex` | 5,558 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCrystalArea/CoralBG03 |
|  | `TrackHWCoralRockFormations` | 5,343 | 1 | _MainTex | trackdo14 | trackdo14: Fungus/Fungus03; trackdo14: Fungus/Fungus01 |
|  | `Track21PropsDecor` | 5,274 | 1 | _MainTex | trackdo21 | trackdo21: WarlordBasDecor/Chain04; trackdo21: WarlordBasDecor/Chain03 |
|  | `MazeFloorSnow` | 5,259 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: TunnelD/SnowFloor; mazesnoggletogdo: MazeSnoggBWStore/SnowGround |
|  | `StableHWCaveRockGlow` | 5,234 | 1 | _MainTex, _MainTex (mask) | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: DragonStableHiddenWorldDraw/GlowRock_05; dragonstablehiddenworldintdo: BGNoCLD/BGRockGlow_02 |
|  | `VanaheimUnderwaterSand` | 5,233 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: CavernMaze/MazeCavernFloor04; underwatervanaheimdo: CavernMaze/MazeCavernFloor01 |
|  | `HatcheryCaveRock` | 5,141 | 3 | _MainTex | hatcheryintdm, hatcheryintdo, dragonstableintdo | dragonstableintdo: FishingArea/FishAreaBottom; dragonstableintdo: BGCaveRocks_NoCLD/BGCaveRocks |
|  | `Hallway Floor01` | 5,118 | 2 | _MainTex | hubcenoteint02do, hubcenoteint01do | hubcenoteint01do: CenoteINTMachineRoom/FloorRamps; hubcenoteint01do: CenoteINTMachineRoom/FloorBottom |
|  | `TrackHWCaveRockCliff` | 5,092 | 1 | _MainTex | trackdo14 | trackdo14: TrackHW/RockPortal |
|  | `WarlordIslandStoneBlock` | 5,085 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: HubWarlordIslandDraw/RockPillars01; hubwarlordislanddo: HubWarlordIslandDraw/RockPillars02 |
|  | `DEWoodDecorCombo` | 5,078 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: DecorProps/WoodFloorBlocker; hubdragonsedgedo: DecorProps/PlatformHouseHiccup |
|  | `StableBWStoneFloor` | 5,054 | 2 | _MainTex (mask) | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: Masks/MaskStoneFloor; valkahideoutintdo: Masks/MaskStoneFloor |
|  | `ReaperShip03` | 5,053 | 3 | _MainTex | stshipgraveyard01mapdo, trackdo20, shipgraveyarddo | shipgraveyarddo: AvatarMarker_Out/SinkingShipMesh; stshipgraveyard01mapdo: ReaperShip/ReaperShipMesh |
|  | `ArcticIceWallA` | 4,984 | 2 | _MainTex | hubarctic01do, mazesnoggletogdo | hubarctic01do: IceGlacierArea/Glacier01; hubarctic01do: IceGlacierArea/FrozenStatueIce |
|  | `HWTidepool` | 4,731 | 1 | _MainTex | hubhiddenworlddo | hubhiddenworlddo: TidePools/TidePoolCoral_01; hubhiddenworlddo: TidePools/TidePoolCoral_05 |
|  | `IceBlast02WetAlpha` | 4,724 | 2 | _MainTex | berkdocksdo, berkdocksnightdo | berkdocksdo: IceBlastTall/IceBlastTallMesh; berkdocksnightdo: IceBlastTall/IceBlastTallMesh |
|  | `SeaGround-08 diffuse` | 4,717 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: FrontArea/Sandbar01 1; underwatervanaheimdo: CavernMaze/MazeCavern02 |
| grass | `MazeBorkGrass` | 4,602 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkRoomPuzzleFloor_Tracker/Floor |
|  | `WildernessDirtPath` | 4,590 | 1 | _MainTex, _SecondaryTex (mask) | hubwilderness01do | hubwilderness01do: Dirt/DirtMask; hubwilderness01do: Dirt/Dirt_01 |
|  | `NBBushTex_Alpha` | 4,324 | 4 | _MainTex | strunestone06mapdo, strunestone07mapdo, stcurseofhgmap01do | stcurseofhgmap01do: Bush/NBBushMesh9; stcurseofhgmap01do: Bush/NBBushMesh8 |
|  | `PirateQueenShipWalkwaysTex` | 4,296 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/WalkwaysDecor; piratequeenshipdo: PirateQueenShip/WalkwaysDecor |
|  | `KrayfinShellBottom` | 4,195 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonBellyMesh01; underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonBellyMesh02 |
|  | `HatcheryCaveDirt` | 4,158 | 3 | _MainTex, _SecondaryTex (mask) | hatcheryintdm, hatcheryintdo, hatcheryint02do | hatcheryint02do: HatcheryLobbyStairway/DirtGround; hatcheryint02do: HatcheryLobbyStairway/Pathway |
|  | `MazeBorkDecorStoneEdges` | 4,113 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: MazeBorkHub/HubDomeRim; mazethawfestdo: PfMazeBorkRoomDecorBoulder/Boxes01 |
|  | `STSnowCliffRockA` | 4,045 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Wing03_L_J/Wing04_L_J; snoggletogmazedo: FinaleRoom/RockFinalRoom |
|  | `HTRockCliffs` | 4,036 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: TrainingArea/Entrance; hubtrainingdo: TrainingArea/RiverRocks |
|  | `DragonsIslandNestRock` | 4,009 | 1 | _MainTex | hubdragonislandintdo | hubdragonislandintdo: Nest/Nest01; hubdragonislandintdo: VolcanoBlocker/VolcanoBlockerMesh |
|  | `DSDreadfallVikingHeadEntrance` | 3,967 | 2 | _MainTex | trackdo15, dragonstabledreadfallintdo | dragonstabledreadfallintdo: DecorProps/VikingHeadEntrance; trackdo15: Track15Draw/VikingHead02 |
|  | `PirateQueenShipDecor02Color` | 3,958 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/MetalDecor02; openoceanvanaheimdo: PirateQueenShip/CraneSmall |
|  | `FarmThawfestWoodB` | 3,939 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Fountain/FountainWoodLatice; farmingthawfestdo: Fountain/FountainWoodFrame |
|  | `WarlordIslandGraniteTex` | 3,849 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: PfWarlordIslandGranite/WarlordIslandGraniteMesh; hubwarlordislanddo: PfWarlordIslandGranite_19/WarlordIslandGraniteMesh |
|  | `HWNBINTTopTex` | 3,838 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: Room_FlightArea/Platforms_02; hubhiddenworldnbintdo: Room_FlightArea/Platforms_01 |
|  | `MazeDFFloorWood` | 3,737 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: BaseRound/Platform01; mazedreadfalldo: BaseRound/Track07 |
|  | `RTDreadfallVikingHeadA` | 3,732 | 2 | _MainTex | trackdo12, trackdo13 | trackdo12: PfRTDreadfallStatueD/RTDreadfallStatueDMesh01; trackdo13: PfRTDreadfallStatueD/RTDreadfallStatueDMesh01 |
|  | `Track21FloorStone` | 3,588 | 1 | _MainTex | trackdo21 | trackdo21: Outside/ExitGate |
|  | `DWKrayfinSkeletonWIngsTail` | 3,588 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonFront2; underwatervanaheimdo: FrontArea/Skeleton01 |
|  | `CenoteIslandRock` | 3,571 | 1 | _MainTex | hubcenotedo | hubcenotedo: HubCenoteIslandDraw/Cove; hubcenotedo: HubCenoteIslandDraw/HubCenoteTop03 |
| grass | `HWTerrainGrass_Alpha` | 3,567 | 1 | _MainTex | hubhiddenworlddo | hubhiddenworlddo: HWTerrainGrass_NOCLD/HWTerrainGrassBlue_Group01; hubhiddenworlddo: HWTerrainGrass_NOCLD/HWTerrainGrassPurple_Group03 |
|  | `DeathsongIslandRockB` | 3,550 | 1 | _MainTex | hubdeathsongislanddo | hubdeathsongislanddo: RockFloor/RockFloorB; hubdeathsongislanddo: RockFloor/RockFloorA |
|  | `StableHWCaveDirt` | 3,549 | 1 | _MainTex, _SecondaryTex (mask) | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: BGNoCLD/BGDirt_01; dragonstablehiddenworldintdo: BGNoCLD/BGDirt_05 |
|  | `BerkDocksDecorCombo` | 3,518 | 6 | _MainTex | berkdocksdo, berkdocksnightdo, sthiddenworld02mapdo | berkdocksdo: Decor/Docks_01; berkdocksdo: Decor/Docks_02 |
|  | `SMCliffRock` | 3,508 | 1 | _MainTex | mazespringdo | mazespringdo: PlatformRoom/PlatformAreaRocks03; mazespringdo: PlatformRoom/PlatformAreaRocks01 |
|  | `RedDeathTibia` | 3,483 | 3 | _MainTex | trackdo17, hubdreadfallracetrackdo, hubdragonislanddo | hubdragonislanddo: RedDeathSkeleton/RedDeathSkeletonMesh; hubdreadfallracetrackdo: RaceTrack17DreadfallDraw/RedDeathSkeletonMesh1 |
|  | `DEBGMountains` | 3,392 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: DragonsEdgeDraw/BGMountains |
|  | `WarlordSlavicShip02` | 3,296 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: PfWarlordIslandShipA_09/WarlordShipMesh; hubwarlordislanddo: PfWarlordIslandShipA_08/WarlordShipMesh |
|  | `HWNBShelfFungusGrowthTexB` | 3,221 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: Room_Climb/CoralDecor_01; hubhiddenworldnbintdo: Room_Climb/CoralDecor_02 |
|  | `MazeDFRockSlateTex` | 3,191 | 2 | _MainTex | mazedreadfalldo, hobblegruntislanddo | hobblegruntislanddo: Outcrop02/PfMazeDFRockSlate; hobblegruntislanddo: Outcrop01/PfMazeDFRockSlate |
|  | `HatcheryCaveDirtDark` | 3,160 | 2 | _MainTex (mask) | hatcheryintdm, hatcheryintdo | hatcheryintdm: GroundNav/Ground; hatcheryintdm: DragonNests/NestNightmareGround |
|  | `PirateQueenShip_Canvas02Color` | 3,082 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: Canvas/CanvasTopBack01; openoceanvanaheimdo: BridgeConrols/CanvasTopBridge |
| grass | `FarmThawfestGrass` | 3,081 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: PfFarmThawfestBuildArea/FarmBuildAreaFloorCLD; farmingthawfestdo: PfFarmThawfestBuildArea/FarmBuildAreaGrassMesh |
|  | `StableCaveRock` | 3,050 | 3 | _MainTex | dragonstablewaterintdo, dragonstablefuhuintdo, dragonstableboulderintdo | dragonstableboulderintdo: BGCaveRock_NOCLD/BGRockWall03; dragonstableboulderintdo: BGCaveRock_NOCLD/BGRockWall04 |
|  | `HCEntranceStairs` | 3,035 | 1 | _MainTex | hubcenotedo | hubcenotedo: PfHCEntranceStairs/StairsBase; hubcenotedo: PfHCEntranceStairs/Stairs08 |
|  | `Track15ArcticGlacierIce` | 3,035 | 1 | _MainTex | trackdo15 | trackdo15: SnowWallsNoLightBake/SnowWall05; trackdo15: SnowWallsNoLightBake/SnowWall01 |
|  | `MazeDFDirtDark` | 3,014 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeDFRoomMildew/DirtPath01; mazedreadfalldo: MazeDFRoomMildew/DirtPath03 |
|  | `MazeSnogCliffRockBlack` | 3,004 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: MazeSnogBWRuins/CaveRock04; mazesnoggletogdo: MazeSnogBWRuins/CaveRock08 |
|  | `EruptodonIslandDirt` | 2,874 | 1 | _MainTex | huberuptodonislanddo | huberuptodonislanddo: HubEruptodonIslandDraw/Path01; huberuptodonislanddo: HubEruptodonIslandDraw/Path03 |
|  | `MazeWallWoodLogs` | 2,842 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: MazeRoomStart/WoodWalls; mazesnoggletogdo: MazeRoomStart/Top |
|  | `RaceTrack19StoneEdges` | 2,782 | 1 | _MainTex | trackdo19 | trackdo19: RaceTrack19CLDs/StonePillar02; trackdo19: RaceTrack19CLDs/StonePillar01 |
|  | `CenoteINT02SandDive` | 2,746 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02DiveRoom/Floor |
|  | `FSNFTorch` | 2,743 | 3 | _MainTex | trackdo07, trackdo05, openoceannightdo | openoceannightdo: PfFSDNTorch/FSNFTorchMesh; openoceannightdo: PfFSDNTorch (1)/FSNFTorchMesh |
|  | `MudrakerSand` | 2,723 | 1 | _MainTex | mudrakerislanddo | mudrakerislanddo: MudrakerTerrainCover/MudrakerTerrainSand |
|  | `ArcticIceWallB2` | 2,685 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: SpeedStingerTunnel/SpeedStingerTunnel1; hubarcticintdo: IceCavernsA/CavernIce01 |
| moss | `TitanMossRock` | 2,685 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandInt/MossRocks01 |
|  | `BerkStone` | 2,662 | 1 | _MainTex | hubberkdo | hubberkdo: Beach/BeachRocks01; hubberkdo: Beach/BeachRocks02 |
|  | `HWNBCrystalshard_01Tex` | 2,657 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCrystalArea/CrystalPillar_08; hubhiddenworldnbdo: HWEntrance/CrystalRock_07 |
|  | `MazeFloorStoneSnow` | 2,599 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfMazePlatformIceBlock_25/PfMazePlatformIceBlock_23; mazesnoggletogdo: MazeRoomIceRink/Top |
|  | `FarmThawfestWoodA` | 2,582 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Fountain/FountainWoodWalkway02; farmingthawfestdo: Fountain/FountainWoodWalkway01 |
|  | `Floor02` | 2,564 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02PlatformRoom/RoomBHallway01; hubcenoteint02do: CenoteINT02PlatformRoom/RoomBHallway02 |
|  | `IceWallA` | 2,481 | 3 | _MainTex | trackdo04, trackdo05, trackdo11 | trackdo04: PfRacingTrackSnow_MtnBase01/RacingTrackSnow_MtnBase01Mesh; trackdo05: PfRacingTrackSnow_MtnBase01/RacingTrackSnow_MtnBase01Mesh |
|  | `HubTrainingWood` | 2,393 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: TrainingArea/DockMain; hubtrainingdo: TrainingArea/DockLowerArea |
|  | `HHStoneFloor` | 2,358 | 2 | _MainTex | hauntedhousedo, nightlightmazedo | hauntedhousedo: IllusionMaze/IllusionMazeFloor; nightlightmazedo: IllusionMaze/IllusionMazeFloor |
|  | `StableAmberNestAlbedo` | 2,357 | 1 | _MainTex | dragonstableamberintdo | dragonstableamberintdo: DragonStableAmber/AmberNest07; dragonstableamberintdo: DragonStableAmber/AmberNest03 |
|  | `GreatHallSchoolWoodWalls` | 2,337 | 3 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo, greathallschoolintdreamdo | greathallschoolintdamageddo: GreatHallSchoolINTDraw/Walkways; greathallschoolintdamageddo: GreatHallSchoolINTDraw/WoodTrimTop |
|  | `StableDreadfallCliffRockA` | 2,289 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: StableDreadfallDrawBGRocks/CaveOpening; dragonstabledreadfallintdo: CenterArea/Rocks01 |
|  | `SMWoodCombo` | 2,283 | 3 | _MainTex | mazespringdo, hauntedhousedo, mazesnoggletogdo | hauntedhousedo: PfWaterWheelTowerA/WaterWheelTowerAMesh; mazesnoggletogdo: IceCycles01/PfMazePlatformIceBlock_23 |
|  | `AuctionPropsComboA` | 2,268 | 4 | _MainTex | strunestone06mapdo, strunestone07mapdo, stcurseofhgmap01do | stcurseofhgmap01do: Props/Boxes; stcurseofhgmap01do: Props/Boxes04 |
|  | `CenoteINTVaultRoom` | 2,257 | 3 | _MainTex | hubcenoteint01do, hubcenoteint02do, hubcenotedo | hubcenotedo: PfHCEruptodonEntranceRoom/DoorFrame; hubcenoteint01do: CenoteINTWaterRoom/Drains |
|  | `HWNB_CoralRockParts_B_Top` | 2,202 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCoralArea/CoralRockParts_B07; hubhiddenworldnbdo: HWCrystalArea/CoralRockParts_B08 |
|  | `DSDreadfallSpiderWebB` | 2,135 | 1 | _MainTex | trackdo12 | trackdo12: SpiderWebs/SpiderWebB_07; trackdo12: SpiderWebs/SpiderWebB_05 |
|  | `TPWallDungeon` | 2,101 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPWallWoodDungeon/TPWalWoodlDungeonMesh |
|  | `TPTotemTarget` | 2,086 | 1 | _MainTex | targetpracticedo | targetpracticedo: PfTPTargetTotemE02/TargetB_Rotate; targetpracticedo: PfTPTargetTotemE02/TargetA_Rotate |
|  | `DWCrystalRockTexA` | 2,012 | 2 | _MainTex | hubhiddenworldnbdo, hubhiddenworlddo | hubhiddenworlddo: PfHWCrystalRockFormation/HWCrystalRockMesh; hubhiddenworldnbdo: HWCrystalArea/CrystalShards |
|  | `MazeDecorStoneSnog` | 2,002 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: MazeRoomWordOfGodSnog_NoCLD/DecorPillarWalls; mazesnoggletogdo: RuinsStone/YoungNightlights |
|  | `FarmBridge` | 1,898 | 7 | _MainTex | hubschooldo, hubschoolhiddenworlddo, farmingoceando | creditsdo: CreditsDraw/BridgeEntrance; dragonstablewaterintdo: StableDecor/BridgeEntrance |
|  | `HWCaveRockGlow` | 1,895 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: RoomCrystalFlight/CrystalAreaRock04; hubhiddenworldnbintdo: RoomMazeA/MazeARock06 |
|  | `CaveDirt` | 1,877 | 3 | _MainTex | dragonstablewaterintdo, hubschooldo, hubschoolhiddenworlddo | dragonstablewaterintdo: WaterPoolDirtCLD/WaterNestPoolDirt01; dragonstablewaterintdo: WaterPoolDirtCLD/WaterNestPoolDirt02 |
|  | `TPDecorDungeonWood` | 1,873 | 1 | _MainTex | targetpracticedo | targetpracticedo: CogsRotate/CogB_Rotate; targetpracticedo: PfTPTargetWheelJ01/TargetWheelMesh |
|  | `TradewindIslandRocksATex` | 1,853 | 2 | _MainTex | hubtradewindislanddo, stsandbuster02mapdo | hubtradewindislanddo: PfTradewindIslandRocksA_08/TradewindIslandRocksAMesh; hubtradewindislanddo: PfTradewindIslandRocksA_12/TradewindIslandRocksAMesh |
|  | `PirateQueenShipClawArmorColor` | 1,797 | 2 | _MainTex | piratequeenshipdo, openoceanvanaheimdo | openoceanvanaheimdo: PirateQueenShip/Hinges; openoceanvanaheimdo: PirateQueenShip/TurretTowers |
|  | `MazeWallStoneSnow` | 1,782 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: MazeRoomWordOfGodSnog_NoCLD/FloorBG; mazesnoggletogdo: MazeRoomIceRink/TunnelRoomFloors |
|  | `DarkDeepCaveRock` | 1,775 | 1 | _MainTex | darkdeepcavesdo | darkdeepcavesdo: CaveTunnels/DarkDeepCaveLavaRoom; darkdeepcavesdo: CaveTunnels/DarkDeepCaveBoneRoom |
|  | `HHStoneWallCombo` | 1,771 | 3 | _MainTex | snoggletogmazedo, nightlightmazedo, hauntedhousedo | hauntedhousedo: PfHHGearA_02/RingE (3); hauntedhousedo: PfHHGearA_02/RingE (2) |
|  | `KrayfinShellIslandIntTex` | 1,763 | 1 | _MainTex | piratequeenshipdo | piratequeenshipdo: KrayfinShellIsland/ShellInt |
|  | `RedDeathToe2` | 1,757 | 3 | _MainTex | trackdo17, hubdreadfallracetrackdo, hubdragonislanddo | hubdragonislanddo: RedDeathSkeleton/RedDeathSkeletonMesh; hubdreadfallracetrackdo: RaceTrack17DreadfallDraw/RedDeathSkeletonMesh1 |
|  | `WarlordSlavicShip03` | 1,757 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: PfWarlordIslandShipA_09/WarlordShipMesh; hubwarlordislanddo: PfWarlordIslandShipA_08/WarlordShipMesh |
|  | `PirateQueenShip_Canvas01Color` | 1,752 | 2 | _MainTex | piratequeenshipdo, openoceanvanaheimdo | openoceanvanaheimdo: Canvas/CanvasTops; piratequeenshipdo: ClawLeft/CanvasTopFrontLeft |
| moss | `StableBWBasaltRockMossTex` | 1,748 | 2 | _MainTex | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: BasaltRock/BasaltRock01; dragonstablebewilderbeastintdo: StableBewilderbeastDraw/BasaltRock037 |
|  | `CenoteINTRuinsDecorA` | 1,742 | 2 | _MainTex | hubcenoteint02do, hubcenotedo | hubcenotedo: NOCLD/SpinningDoor_NOCLD; hubcenoteint02do: CenoteINT02PlatformRoom/PlatformDoorways01 |
|  | `ArcticIceWallAAlbedo` | 1,735 | 1 | _MainTex | openoceannorthernlightsdo | openoceannorthernlightsdo: ArcticIceBerg/ArcticIceBergMesh |
|  | `FarmDFRock` | 1,731 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: DreadfallFarmDraw/Cliff06; farmingdreadfalldo: DreadfallFarmDraw/CliffTunnel03 |
|  | `FarmThawfestWallStone` | 1,725 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Fountain/FountainWalls; farmingthawfestdo: Fountain/FountainWallTunnel |
|  | `GridBox_Default` | 1,718 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: PfHHMemoryTileD/HHMemorySharpMesh; snoggletogmazedo: WingFan01_L_J/WingFan02_L_J |
|  | `EruptodonShardA` | 1,686 | 1 | _MainTex | huberuptodonislanddo | huberuptodonislanddo: HubEruptodonIslandDraw/Shard02; huberuptodonislanddo: HubEruptodonIslandDraw/Shard01 |
|  | `FarmThawfestPaddleWheel` | 1,637 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: WaterWheels/WaterWheelMesh04; farmingthawfestdo: WaterWheels/WaterWheelMesh03 |
|  | `CenoteINT02RockSurface` | 1,625 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02DiveRoom/DiveRoomWalls03; hubcenoteint02do: CenoteINT02DiveRoom/DiveRoomWalls07 |
|  | `VanaheimUnderwaterRockCoral` | 1,618 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: FrontArea/SeaStacksFront; underwatervanaheimdo: BackArea/SeaStack010 |
|  | `DarkDeepCavesBonePileTile` | 1,608 | 1 | _MainTex (mask) | darkdeepcavesdo | darkdeepcavesdo: DirtPaths/BonePile |
|  | `KrayfinSkeletonHead` | 1,523 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: KrayfinSkeletons/DWKrayfinSkeletonHeadNeckMesh |
|  | `ClubHouseINTFloor` | 1,514 | 1 | _MainTex | declubhouseintdo | declubhouseintdo: ClubhouseINT/Floor; declubhouseintdo: ClubhouseINT/UpperLoft |
|  | `StableBWStableSpot` | 1,490 | 2 | _MainTex | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: StableBewilderbeastDraw/Stable03; dragonstablebewilderbeastintdo: StableBewilderbeastDraw/Stable01 |
|  | `MazeDFRock` | 1,463 | 1 | _MainTex, _MainTex (mask) | mazedreadfalldo | mazedreadfalldo: PfMazeDFChickenRoom/RockPaths; mazedreadfalldo: HallwayLeft/CaveRock |
|  | `HWNBCoralRockTex` | 1,450 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCrystalArea/HWNBCoralRockA4; hubhiddenworldnbdo: HWCoralArea/HWNBCoralRockD |
|  | `FSWhisperingDeathTunnelDirt` | 1,432 | 1 | _MainTex | berkcavesdo | berkcavesdo: CaveTunnels/TunnelEntrance; berkcavesdo: CaveTunnels/TunnelJunctionBonePile |
|  | `FTUECaveDirtDark` | 1,430 | 1 | _MainTex (mask) | hubftuedo | hubftuedo: FTUECave/CaveFloor; hubftuedo: FTUECave/FloorCage |
|  | `FTUECaveDirt` | 1,430 | 1 | _SecondaryTex (mask) | hubftuedo | hubftuedo: FTUECave/CaveFloor; hubftuedo: FTUECave/FloorCage |
|  | `HCEruptodonStatueCenter01` | 1,401 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCEruptodonStatueCenter/HCEruptodonStatueCenterMesh |
|  | `PirateQueenShipPistonTex` | 1,361 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PaddleWheelPistons/Pistons; openoceanvanaheimdo: PirateQueenShip/Spears_NOCollision |
|  | `WarlordIslandWoodDecor` | 1,343 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: HubWarlordIslandDraw/MetalGate; hubwarlordislanddo: HubWarlordIslandDraw/Spikes03 |
|  | `PathwayGreyRock` | 1,304 | 2 | _MainTex | hubschooldo, hubschoolhiddenworlddo | hubschooldo: InnerGroup/Switchbacks; hubschooldo: InnerGroup/LookoutPortalMesh |
|  | `QuizPuzzleCombo` | 1,285 | 3 | _MainTex | mazesnoggletogdo, mazethawfestdo, mazedreadfalldo | mazedreadfalldo: PfMazeRoomQuizPlatforms/Platform05; mazesnoggletogdo: PfMazeRoomQuizPlatforms/Platform05 |
|  | `FarmDFRedDeathRib` | 1,250 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: Bones/RedDeathRibsMesh |
|  | `TreeLeaves01` | 1,242 | 2 | _MainTex | hublookoutdo, hubschoolhiddenworlddo | hublookoutdo: HubLookoutDraw/PineTreeLeaves01; hublookoutdo: HubLookoutDraw/PineTreeLeaves02 |
|  | `CreditsDirtRubble` | 1,230 | 1 | _MainTex | creditsdo | creditsdo: Island/Dirt01; creditsdo: Island/Platform |
|  | `MazeBorkTidalPlatformGear` | 1,209 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkTidalGearA (5)/Gear; mazethawfestdo: PfMazeBorkTidalGearA (4)/Gear |
|  | `EruptodnShardB` | 1,208 | 1 | _MainTex | huberuptodonislanddo | huberuptodonislanddo: HubEruptodonIslandDraw/IslandShardRock01; huberuptodonislanddo: HubEruptodonIslandDraw/OutCastShardBMesh |
|  | `SandbusterCaveRock` | 1,178 | 1 | _MainTex | sandbusterlairintdo | sandbusterlairintdo: PfSandbusterCaveINTDraw/CaveTop02; sandbusterlairintdo: PfSandbusterCaveINTDraw/CaveFloor |
|  | `StablePenHay` | 1,171 | 3 | _MainTex | dragonstableboulderintdo, dragonstablefuhuintdo, dragonstableintdo | dragonstableboulderintdo: DragonStablesBoulderINTDraw/HayNest05; dragonstableboulderintdo: DragonStablesBoulderINTDraw/HayNest04 |
|  | `WarlordShipA04` | 1,171 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfWarlordShipA/WarlordShipMesh; glacierislanddo: PfWarlordShipA (1)/WarlordShipMesh |
| moss | `CenoteINTRuinsDecorAMoss` | 1,156 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: CenoteINTMemoryRoomCavern/MemoryRoomCavernWalls; hubcenoteint01do: CenoteINTMachineRoom/CenterShaftTop |
|  | `TrackHWCrystalShard` | 1,153 | 1 | _MainTex | trackdo14 | trackdo14: TrackCoral/CrystalShards01; trackdo14: TrackCoral/CrystalShards02 |
|  | `TPDecorPillars` | 1,129 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPDungeon/Pillars; targetpracticedo: TPEnd/TPEndMesh |
|  | `MazeBorkDecorStone` | 1,111 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: MazeBorkHub/HubPillars; mazethawfestdo: PfMazeBorkRoomJunction_Tracker/Pillars |
|  | `RTDreadfallStoneDecorWallA` | 1,101 | 1 | _MainTex | trackdo13 | trackdo13: DecorProps/StoneGate01 |
|  | `IceBlast03WetAlpha` | 1,093 | 2 | _MainTex | berkdocksdo, berkdocksnightdo | berkdocksdo: IceBlastParts/IceBlastShardA; berkdocksdo: IceBlastParts/IceBlastShardD |
|  | `StableLavaCaveRock` | 1,092 | 1 | _MainTex | dragonstablelavaintdo | dragonstablelavaintdo: DragonStableLavaIntDO/RockNest03; dragonstablelavaintdo: DragonStableLavaIntDO/RockNest04 |
|  | `SMStoneFloor` | 1,092 | 1 | _MainTex | mazespringdo | mazespringdo: DoorMaze/MazeFloor |
|  | `STStoneFloor` | 1,092 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: DoorMaze/MazeFloor; snoggletogmazedo: WingFan01_L_J/WingFan02_L_J |
|  | `PirateQueenShipDecor` | 1,080 | 2 | _MainTex | piratequeenshipdo, openoceanvanaheimdo | openoceanvanaheimdo: PirateQueenShip/CanvasSupports; openoceanvanaheimdo: PirateQueenShip/BackSpikes |
|  | `WildernessScoriaTex` | 1,071 | 1 | _MainTex | hubwilderness01do | hubwilderness01do: _Rocks/PfWildernessScoriaRock (9); hubwilderness01do: _Rocks/PfWildernessScoriaRock (8) |
|  | `SheepBase` | 1,068 | 23 | _MainTex | strunestone03mapdo, strunestone06mapdo, trackdo02 | trackdo21: PfFSWDSheepBase04/FSWDSheepBaseMesh; strunestone03mapdo: PfFSWDSheepBase02/FSWDSheepBaseMesh |
|  | `ArmorWingRock04Combo` | 1,063 | 1 | _MainTex | armorwingislanddo | armorwingislanddo: ArmorWingIslandDraw/ArmorWingOutcropping02 |
|  | `DSIslandDeathsongNest` | 1,059 | 1 | _MainTex | hubdeathsongislanddo | hubdeathsongislanddo: DSIslandDeathsongNest/DeathsongNestMesh |
|  | `MazeDFRockScoriaTex` | 1,057 | 2 | _MainTex | mazedreadfalldo, hobblegruntislanddo | hobblegruntislanddo: PfMazeDFRockScoria/MazeDFRockScoriaMesh; mazedreadfalldo: PfMazeDFRockScoria_07/MazeDFRockScoriaMesh |
|  | `FarmThawfestScoriaRockTex` | 1,055 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: _Objects/PfFarmThawfestScoriaRock_15; farmingthawfestdo: _Objects/PfFarmThawfestScoriaRock_08 |
|  | `StableBWScoria` | 1,048 | 2 | _MainTex | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: BWScoria/BWScoria04; dragonstablebewilderbeastintdo: BWScoria/BWScoria03 |
|  | `FarmDFReadDeathSkull` | 1,033 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: Bones/RedDeathSkullMesh; farmingdreadfalldo: Bones/RedDeathJawMesh |
|  | `DoWArchway` | 1,021 | 2 | _MainTex | hubcenotedo, hubcenoteint02do | hubcenotedo: HCBridgePillar02/BridgePillar02_Top; hubcenotedo: HCBridgePillar03/BridgePillar03_Top |
|  | `MazeSnogIceRink` | 1,003 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfMazeRoomSnogIceRinkPlayArea/MazeDecorColorBoardFrame; mazesnoggletogdo: PfMazeRoomSnogIceRinkPlayArea/PfSTWordTileA (2) |
|  | `DragonHunterBoat04` | 990 | 3 | _MainTex | shipgraveyarddo, dragonhunterbasedo, hubauctionislanddo | shipgraveyarddo: DragonHunterBoatA/DragonHunterBoatAMesh; dragonhunterbasedo: DragonHunterBoatB/DragonHunterBoatBMesh |
| grass | `SMGrass` | 987 | 1 | _MainTex | mazespringdo | mazespringdo: FinaleRoom/SMGrassPaths |
|  | `PirateQueenShip_BoilerPlateArmorColor` | 986 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/BoilerArmor; piratequeenshipdo: PirateQueenShip/BoilerArmor |
| grass | `SpringMazeGrassRock` | 972 | 1 | _MainTex | mazespringdo | mazespringdo: FinaleRoom/SpringRocks03; mazespringdo: FinaleRoom/SpringRockWalls |
|  | `DSDreadfallVikingHeadC` | 958 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: DecorProps/DSDreadfallVikingHeadCTex |
|  | `MazeDecorWood` | 955 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: MazeRoomBalls/PfSTWordTileG (5); mazesnoggletogdo: MazeRoomBalls/Entry05 |
|  | `MazeDFRockPathTex` | 941 | 1 | _SecondaryTex (mask) | mazedreadfalldo | mazedreadfalldo: PfMazeDFChickenRoom/RockPaths |
|  | `FarmDFWoodDecorA` | 931 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: Props/Bridge06; farmingdreadfalldo: Props/Bridge05 |
|  | `DeathsongNestNest` | 913 | 1 | _MainTex | berkfarmdo | berkfarmdo: BerkFarmDeathsongNest/BerkFarmDeathsongNestMesh |
|  | `MazeDFDecorStoneEdges` | 904 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeDFHub/HubDomeRim; mazedreadfalldo: MazeRoomQuiz/DecorEdges |
|  | `MazeDFDirtTunnel` | 900 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: HallwayLeft/FSWDTunnelStraightMesh02; mazedreadfalldo: SpiderWebs_NoCLD/DirtTunnel01 1 |
|  | `MazeDFPushRoomTex` | 887 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: PfMazeDFPushBlockRoom/Rails; mazedreadfalldo: PfMazeDFPushBlockRoom/GameFloor |
|  | `CenoteINT01TempleFloor` | 884 | 2 | _MainTex | hubcenoteint02do, hubcenotedo | hubcenotedo: PfHCEruptodonEntranceRoom/Floor; hubcenotedo: PfHCEruptodonEntranceRoom/ExitRamp |
|  | `CaveRockBoulders` | 860 | 3 | _MainTex | hatcheryintdm, hatcheryintdo, dragonstableintdo | dragonstableintdo: Entrance/EntranceRockPillars; hatcheryintdm: DragonNests/NestGronckle |
|  | `TPStoneFloor` | 858 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPEnd/TPEndMesh |
|  | `MazeBorkLavaScoria` | 857 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkLavaDecor/LavaRockScoriaMesh01 |
|  | `StableHWNBDWShelfFungusGrowthTexA` | 855 | 1 | _MainTex | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: DragonStableHiddenWorldDraw/HWShelfFungus_04; dragonstablehiddenworldintdo: DragonStableHiddenWorldDraw/HWShelfFungus_03 |
|  | `CenoteINTRockEdgeBlackAlbedo` | 853 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02PlatformRoom/RoomRockEdgeA; hubcenoteint02do: CenoteINT02FlowerRoom/FlowerRoomCave |
|  | `HatcheryStoneAltar` | 846 | 8 | _MainTex | hatcheryintdm, hatcheryintdo, hatcheryint02do | creditsdo: CreditsDraw/FirePitBase02; creditsdo: CreditsDraw/FirePitBase01 |
|  | `MazeBorkPlatform` | 827 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: MazeBorkRoomQuiz/DomeFloor |
|  | `FloorStoneLava` | 813 | 3 | _MainTex | dragonstablefuhuintdo, dragonstableamberintdo, dragonstablelavaintdo | dragonstableamberintdo: StableProps/Entrance; dragonstablefuhuintdo: DragonStableFuHuINTDraw/Floor |
|  | `MazeDFDome` | 804 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: PfMazeDFWoodBridge (1)/Platform02; mazedreadfalldo: PfMazeDFWoodBridge (1)/Platfor01 |
|  | `PirateQueenBoilerAshes` | 798 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/BoilerCoals; piratequeenshipdo: PirateQueenShip/BoilerCoals |
| moss | `CenoteINTMossRock` | 793 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02GeyserRoom/GeyserMossRock; hubcenoteint02do: CenoteINT02EscapeRoom/BabyRoomMossRock |
|  | `WarlordIslandTowerDecor` | 782 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: Towers/TowerDDecor; hubwarlordislanddo: Towers/TowerCDecor |
|  | `PirateQueenShipSegmentedMetal` | 777 | 1 | _MainTex | piratequeenshipdo | piratequeenshipdo: RampSegmentRight/RampSegmentRight03; piratequeenshipdo: RampSegmentLeft/RampSegmentLeft03 |
|  | `PirateQueenTurretCrossbow` | 764 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenTurretCrossbow/TurretCrossbow; piratequeenshipdo: PirateQueenTurretCrossbow/TurretCrossbow |
|  | `PineBranchSnow` | 742 | 1 | _MainTex | hubarctic01do | hubarctic01do: Trees_NoCLD/TreeLeavesNoCLD_10; hubarctic01do: Trees_NoCLD/TreeLeavesNoCLD_05 |
|  | `MazeBorkLavaMetalGrate` | 737 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkLavaDecor/GrateFloor; mazethawfestdo: PfMazeBorkLavaDecor/GrateWall |
|  | `HatcheryNightmareNestRock` | 736 | 2 | _MainTex | hatcheryintdm, hatcheryintdo | hatcheryintdm: DragonNests/NestRumblehorn; hatcheryintdm: DragonNests/NestNightmare |
|  | `HatcheryIntStoneFloor` | 723 | 3 | _MainTex | dragonstableintdo, hatcheryintdm, hatcheryintdo | dragonstableintdo: CustomizeAssets/Floor_TextureChange; dragonstableintdo: DragonEggHatchery/HatchAreaFloor |
|  | `ReaperINTCombo` | 721 | 3 | _MainTex | auctionshipintdo, reaperintdo, sinkingboatintdo | auctionshipintdo: DCReaperWall60Ext/DcReaperWall60ExtMesh; reaperintdo: DCReaperWall60Ext/DcReaperWall60ExtMesh |
|  | `WarlordIslandWoodDecorTower` | 719 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: Towers/TowerDWood; hubwarlordislanddo: Towers/TowerCWood |
|  | `HCEruptodonStatueCenter02` | 716 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCEruptodonStatueCenter/HCEruptodonStatueCenterMesh |
|  | `HWNBThermalVentSmallTex` | 710 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: HWNBThermalVentSmall/HWNBThermalVentSmall_mesh |
|  | `MazeFloorStone` | 685 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: Ice/IceRinkFloor; mazesnoggletogdo: MazeRoomIceRink2022/TunnelRoomFloors |
|  | `DragonHunterBoat02` | 683 | 3 | _MainTex | hubauctionislanddo, shipgraveyarddo, dragonhunterbasedo | shipgraveyarddo: DragonHunterBoatA/DragonHunterBoatAMesh; dragonhunterbasedo: DragonHunterBoatB/DragonHunterBoatBMesh |
|  | `Track15TorchPot` | 677 | 1 | _MainTex | trackdo15 | trackdo15: Track15Draw/VaseTorch_03; trackdo15: Track15Draw/VaseTorch_02 |
|  | `HWMushroomsTEX` | 672 | 2 | _MainTex | hubhiddenworldnbdo, hubhiddenworlddo | hubhiddenworlddo: DecorMushrooms/MushroomsAreaA; hubhiddenworlddo: DecorMushrooms/MushroomsAreaB |
|  | `StableBoulderDirt` | 669 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: DragonStablesBoulderINTDraw/Floor; dragonstableboulderintdo: DragonStablesBoulderINTDraw/Pathway |
|  | `StableHWCliffRockTex` | 638 | 1 | _MainTex | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: TidepoolRock/CaveRock_02; dragonstablehiddenworldintdo: BGNoCLD/CaveRockBG_01 |
|  | `VolcanoPlug` | 632 | 1 | _MainTex | hubdragonislanddo | hubdragonislanddo: VolcanicPlug/VolcanicPlugMesh |
|  | `RedDeathRib_512x512` | 625 | 3 | _MainTex | hubdragonislanddo, trackdo17, hubdreadfallracetrackdo | hubdragonislanddo: RedDeathSkeleton/RedDeathSkeletonMesh; hubdreadfallracetrackdo: NoCLD/RedDeathSkeletonMesh3 |
|  | `MazeDFHallway` | 620 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: HallwayRight/DecorEdges; mazedreadfalldo: HallwayLeft/DEcor |
|  | `ablack` | 614 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: Decks/UpperDeck; piratequeenshipdo: Decks/UpperDeck |
|  | `SCRockCliff` | 596 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: ScuttleclawIslandDraw/IceOutcropping_06; scuttleclawislanddo: ScuttleclawIslandDraw/IceOutcropping_05 |
|  | `PirateQueenShip_ArmorSides02Color` | 576 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/ArmorSides; piratequeenshipdo: PirateQueenShip/ArmorSides |
|  | `FishingBoatWreckedTex` | 572 | 3 | _MainTex | helheimsgatedo, openoceando, strunestone08mapdo | helheimsgatedo: PfFishingBoatWrecked/FishingBoatWreckedMesh; openoceando: PfFishingBoatWrecked/FishingBoatWreckedMesh |
|  | `SeaGround-07 diffuse` | 554 | 1 | _MainTex | underwatervanaheimdo | underwatervanaheimdo: FrontArea/CoralRocks01; underwatervanaheimdo: BackArea/CoralRocks03 |
|  | `NBFountainStone` | 553 | 1 | _MainTex | hubberknewdo | hubberknewdo: NewBerkIslandDecor/FountainBase |
|  | `FarmThawfestHangingPlants` | 547 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Plants_NOCLD/FountainPlantsINT05_NoCLD; farmingthawfestdo: Plants_NOCLD/FountainPlantsINT02_NoCLD |
|  | `LargePileOfBones` | 544 | 1 | _MainTex | hubvanaheimdo | hubvanaheimdo: PfVanaheimBonePileA_06/DSBonePileMesh; hubvanaheimdo: PfVanaheimBonePileA_05/DSBonePileMesh |
|  | `HTPathwayRock` | 541 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: TrainingArea/RockBridge; hubtrainingdo: TrainingArea/TargetPracticeMound |
|  | `FarmDirt` | 540 | 1 | _MainTex | farmingdo | farmingdo: FarmDraw/StreamDirt |
|  | `HatcheryZipplebackNestRock` | 540 | 2 | _MainTex | hatcheryintdm, hatcheryintdo | hatcheryintdm: DragonNests/NestZippleback; hatcheryintdm: DragonNests/NestZipplebackBG |
|  | `DWCrystalRockGreen` | 535 | 1 | _MainTex | hubhiddenworlddo | hubhiddenworlddo: DecorCrystals/CrystalRockShards08; hubhiddenworlddo: DecorCrystals/CrystalRockShards09 |
|  | `AICombo01` | 524 | 2 | _MainTex | glacierislanddo, scuttleclawislanddo | glacierislanddo: NOCLD/Stage (6); glacierislanddo: NOCLD/Stage (5) |
|  | `STMazeCombo02` | 510 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Head_J/Nose_R_J; snoggletogmazedo: terrorSplineB/Waypoint 0 |
|  | `HWNBCrystalShardWhiteTex` | 506 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: RoomCrystalFlight/CrystalBlocker011; hubhiddenworldnbintdo: RoomCrystalFlight/CrystalBlocker015 |
|  | `LabInterior` | 495 | 1 | _MainTex | labintdo | labintdo: LabInterior/Floor; labintdo: LabInterior/WallStruts |
|  | `DreadfallPlatform` | 489 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: DecorProps/DreadfallPlatformMesh4; dragonstabledreadfallintdo: DecorProps/DreadfallPlatformMesh2 |
|  | `TPDungeonWall` | 489 | 1 | _MainTex | targetpracticedo | targetpracticedo: BlackSmithRoomB/GratesB; targetpracticedo: TPWallWoodDungeonSm/TPWalWoodlDungeonSmMesh |
|  | `SMStoneRock` | 483 | 1 | _MainTex | mazespringdo | mazespringdo: PlatformRoom/StoneRocks; mazespringdo: FinaleRoom/Rocks01 |
|  | `HCDownspoutTex` | 478 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: CenoteINTWaterRoom/WaterSpoutBase02; hubcenoteint01do: CenoteINTWaterRoom/WaterSpoutBase01 |
|  | `MazeDFDecorStone` | 477 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeDFHub/HubPillars; mazedreadfalldo: MazeRoomJunction/Pillars |
|  | `STMazePlatformIcon` | 477 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfMazeSnogHangingChain_01/BaseMesh; mazesnoggletogdo: MazePlatformIcon/WreathGarland01_1 |
|  | `MazeDecorColorPadTex` | 468 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: ButtonParent05/GuessButton05; mazesnoggletogdo: Tail01_J/TailFan01_R_J |
|  | `MazeBorkMetalStrikeRoom` | 464 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: MazeBorkRoomDecorStrike/SpiralPlatforms03; mazethawfestdo: MazeBorkRoomDecorStrike/SpiralPlatforms02 |
|  | `GHSchoolINTWoodDecorA` | 462 | 3 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo, greathallschoolintdreamdo | greathallschoolintdamageddo: GreatHallSchoolINTDraw/WoodTrimBot; greathallschoolintdamageddo: GreatHallSchoolINTDraw/Railing |
|  | `FTUECaveInRock` | 462 | 2 | _MainTex | hatcheryintdo, hubftuedo | hatcheryintdo: Rocks/PfScoria_02; hubftuedo: FTUECave/CaveScoria02 |
|  | `StSnowArcticIsland` | 453 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfSTArcticLayout01/RockDecor1; glacierislanddo: PfSTArcticLayout01/SmallRock035 |
|  | `StableBWBGRockWall` | 450 | 2 | _MainTex (mask) | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: Masks/MaskMossRocks; valkahideoutintdo: Masks/MaskMossRocks |
|  | `PirateQueenCranes` | 444 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/DeckCranes; openoceanvanaheimdo: PirateQueenShip/CraneSmall |
|  | `AIVPirateQueenArchway` | 439 | 1 | _MainTex | hubauctionislandvanaheimdo | hubauctionislandvanaheimdo: AIVPirateQueenArchWay01/AIVPirateQueenArchWay01Mesh |
|  | `ReadDeathSkull` | 437 | 1 | _MainTex | hubdragonislanddo | hubdragonislanddo: RedDeathSkeleton/RedDeathSkeletonMesh |
|  | `HallWayWalls01` | 436 | 2 | _MainTex | hubcenoteint02do, hubcenoteint01do | hubcenoteint01do: CenoteINTMemoryRoom/Platforms; hubcenoteint02do: CenoteINT02EscapeRoom/FallingFloorRoom |
|  | `STKrayfinIslandRock` | 433 | 3 | _MainTex | glacierislanddo, starctict01mapdo, stsandbuster01mapdo | glacierislanddo: PfSTArcticLayout01/SmallRock035; glacierislanddo: PfSTArcticLayout01/SmallRock041 |
|  | `PineBranch` | 432 | 1 | _MainTex | hubschooldo | hubschooldo: InnerGroup/PineLeaves |
|  | `STSnowmanScare` | 432 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfSTSnowmanScare (4)/STSnowmanScareMainMesh; mazesnoggletogdo: PfSTSnowmanScare (2)/STSnowmanScareMainMesh |
|  | `STGlacierIce` | 429 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Head_J/Nose_R_J; snoggletogmazedo: Tunnel02/Tunnel02Walls01 |
|  | `HCEruptodonStatues` | 427 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCEruptodonStatueRight/HCEruptodonStatueRightMesh; hubcenotedo: HCEruptodonStatueLeft/HCEruptodonStatueLeftMesh |
|  | `StableBWWood` | 420 | 2 | _MainTex | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: StableBewilderbeastDraw/Bridge01; dragonstablebewilderbeastintdo: StableBewilderbeastDraw/Bridge02 |
|  | `StableWaterStoneDecorB` | 405 | 2 | _MainTex | dragonstablewaterintdo, dragonstableboulderintdo | dragonstableboulderintdo: DragonStablesBoulderINTDraw/StableStairs; dragonstableboulderintdo: DragonStablesBoulderINTDraw/EntranceStairs |
|  | `StonePlatform` | 405 | 3 | _MainTex | hubschooldo, hubschoolhiddenworlddo, hubtrainingdo | hubschooldo: InnerGroup/TradingPostOutcropping; hubschooldo: InnerGroup/HatcheryPillarBase02 |
|  | `RuinsStoneSnow_Tex` | 397 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: Ruins/Bridge; hubarcticintdo: Ruins/RuinsBridge |
|  | `WildernessStonePlatform` | 397 | 1 | _MainTex | hubwilderness01do | hubwilderness01do: HubWildernessDecor/StonePlatform01; hubwilderness01do: HubWildernessDecor/StonePlatform02 |
|  | `STMazeCombo03` | 395 | 2 | _MainTex | snoggletogmazedo, hubberkdo | hubberkdo: SnoggletogMazeSign/STDecor; snoggletogmazedo: Head_J/EyeLidUp_L_J |
|  | `STStoneWallComboA` | 394 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Tunnel05/Tunnel05Walkway; snoggletogmazedo: Terror_LightRoom/StonePlatform |
|  | `AIPirateQueenCanvas` | 391 | 1 | _MainTex | hubauctionislandvanaheimdo | hubauctionislandvanaheimdo: AIVStormheartThrone/Canopy; hubauctionislandvanaheimdo: AIVPirateQueenAuction/Canopy01 |
|  | `PirateQueenShipBridgeDecor` | 384 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/BridgeTower; openoceanvanaheimdo: BridgeConrols/Bridge |
|  | `VanaheimSeastackRockDamaged` | 380 | 2 | _MainTex | hubvanaheimdo, hubvanaheimnightdo | hubvanaheimdo: SeastacksGroup/SeastackDamaged; hubvanaheimnightdo: SeastacksGroup/SeastackDamaged |
|  | `MazeBorkLavaRock` | 377 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkLavaDecor/LavaRock; mazethawfestdo: PfMazeBorkLavaDecor/LavaRockINT02 |
|  | `GHFirePit` | 376 | 5 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo, glacierislanddo | greathallschoolintdamageddo: PfGreatHallFirePitLong_01/GreatHallFirePitLongMesh; greathallschoolintdo: PfGreatHallFirePitLong_01/GreatHallFirePitLongMesh |
|  | `MazeDFDoorLocksTex` | 373 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: NoCLD/Chains; mazedreadfalldo: Platform/MetalPlates |
|  | `SMStoneWallCombo` | 371 | 1 | _MainTex | mazespringdo | mazespringdo: FakeWallMaze/SMMemoryMazeWalls; mazespringdo: Terror_LightRoom/StonePlatform 1 |
|  | `TitanDecorCombo` | 357 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandInt/Stairs; titanislanddo: TitanIslandInt/Bridge01 |
|  | `MazeBorkTidalPlatformWood` | 354 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkTidalPlatform (33)/MazeBorkTidalPlatformMesh; mazethawfestdo: PfMazeBorkTidalPlatform (32)/MazeBorkTidalPlatformMesh |
|  | `StableBWStonePlatform` | 346 | 2 | _MainTex | dragonstablebewilderbeastintdo, valkahideoutintdo | dragonstablebewilderbeastintdo: StableBewilderbeastDraw/BWPlatform; valkahideoutintdo: StableBewilderbeastDraw/BWPlatform |
|  | `Tidepool` | 339 | 2 | _MainTex | helheimsgatedo, shipgraveyarddo | helheimsgatedo: TidePool/TidePoolCoral; shipgraveyarddo: ShipwreckTidePool/TidePoolCoral02 |
|  | `StableHWTidepool` | 333 | 1 | _MainTex | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: TidepoolRock/TidePoolCoral_01; dragonstablehiddenworldintdo: TidepoolRock/TidePoolRock_01 |
|  | `Table` | 333 | 2 | _MainTex | strunestone01mapdo, labintdo | labintdo: LabTable/LabBase; strunestone01mapdo: LabTable/LabBase |
|  | `WarlordShipA02` | 326 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfWarlordShipA/WarlordShipMesh; glacierislanddo: PfWarlordShipA (1)/WarlordShipMesh |
|  | `HHStonePillarA` | 324 | 2 | _MainTex | hauntedhousedo, nightlightmazedo | hauntedhousedo: FakeWallMaze/FakeMaze_Walls; nightlightmazedo: FakeWallMaze/FakeMaze_Walls |
|  | `DSDreadfallVikingHeadD` | 317 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: DecorProps/DSDreadfallVikingHeadD1 |
|  | `MazeSnogPlatformWoodComboB` | 315 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: STWordTileD/HangingPlatform05; mazesnoggletogdo: Platforms/MovingPlatform_Horizontal_9 |
|  | `MazeDreadfallPlatform` | 313 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfMazeSnogHangingChain_01/ChainMesh; mazesnoggletogdo: MazeRoomQuiz/DomeFloor |
|  | `HWNBCoralRockPartsBottomBTex` | 312 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWCoralArea/CoralRockParts_B07; hubhiddenworldnbdo: HWCrystalArea/CoralRockParts_B9 |
|  | `TPDecorDungeonA` | 311 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPEnd/TPEndMesh |
|  | `NBStage` | 310 | 1 | _MainTex | hubberknewdo | hubberknewdo: PfNBStage/Stage; hubberknewdo: PfNBStage/Pillars |
|  | `Track15ArcticIceAlpha` | 308 | 1 | _MainTex | trackdo15 | trackdo15: IceWall/IceWall04 |
|  | `StableBoulderTunnel` | 304 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: DragonStablesBoulderINTDraw/Cliff; dragonstableboulderintdo: DragonStablesBoulderINTDraw/Tunnel01 |
|  | `MazeBorkFloorGrateStrike` | 301 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: MazeBorkRoomDecorStrike/MetalCatwalk05; mazethawfestdo: MazeBorkRoomDecorStrike/MetalCatwalk02 |
|  | `MazeBorkLavaStoneBlockTex` | 294 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkLavaPillarShort (6)/PillarPlatformSm; mazethawfestdo: PfMazeBorkLavaDecor/GrateFloor |
|  | `WarlordSlavicShipSkull` | 291 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: PfWarlordIslandShipA_09/DragonSkull; hubwarlordislanddo: PfWarlordIslandShipA_08/DragonSkull |
|  | `DragonHunterBoat03` | 289 | 3 | _MainTex | hubauctionislanddo, shipgraveyarddo, dragonhunterbasedo | shipgraveyarddo: DragonHunterBoatA/DragonHunterBoatAMesh; dragonhunterbasedo: DragonHunterBoatA/DragonHunterBoatAMesh |
|  | `PirateQueenShipRudder` | 288 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: Rudders/RudderRight; openoceanvanaheimdo: Rudders/RudderLeft |
|  | `RedDeathPelvis` | 286 | 1 | _MainTex | hubdragonislanddo | hubdragonislanddo: RedDeathSkeleton/RedDeathSkeletonMesh |
|  | `PirateQueenTurretCatapult` | 283 | 2 | _MainTex | piratequeenshipdo, hubauctionislandvanaheimdo | hubauctionislandvanaheimdo: PirateQueenTurretCatapult/PirateQueenTurretCatapultBase; piratequeenshipdo: PirateQueenTurretCatapult/PirateQueenTurretCatapultBase |
|  | `HWNBINTBottomTex` | 278 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: Room_FlightArea/Platforms_01; hubhiddenworldnbintdo: Room_FlightArea/Platforms_02 |
|  | `CenoteINTDecorComboB` | 276 | 2 | _MainTex | hubcenoteint02do, hubcenoteint01do | hubcenoteint01do: CenoteINTTreasureRoom/TreasureRoomBridge; hubcenoteint01do: CenoteINTMemoryRoomCavern/MemoryRoomCavernBridge |
|  | `DeathsongNestBone` | 270 | 2 | _MainTex | hubdeathsongislanddo, berkfarmdo | berkfarmdo: BerkFarmDeathsongNest/Bones; hubdeathsongislanddo: DSIslandDeathsongNest/NestBones |
|  | `GreatHallSchoolDecorA` | 270 | 3 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo, greathallschoolintdreamdo | greathallschoolintdamageddo: GreatHallSchoolINTDraw/DraonHeads; greathallschoolintdamageddo: GreatHallSchoolINTDraw/StageArchway |
|  | `StoreBuilding` | 265 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: Store_LOD0(Clone)/StoreMesh |
|  | `NBWoodPlatform_Tex` | 264 | 1 | _MainTex | hubberknewdo | hubberknewdo: NewBerkIslandDecor/NBWoodPlatform |
|  | `HHWoodDoor` | 262 | 2 | _MainTex | hauntedhousedo, nightlightmazedo | hauntedhousedo: TerrorRoom/WalkingBeam (2); hauntedhousedo: TerrorRoom/WalkingBeam (1) |
|  | `NBTreeBark` | 262 | 5 | _MainTex | hubberknewdo, strunestone06mapdo, strunestone07mapdo | hubberknewdo: NewBerkTrees/NBPineTree03; hubberknewdo: NewBerkTrees/NBPineTree05 |
|  | `BerkDocksPropsDecor` | 258 | 2 | _MainTex | berkdocksdo, berkdocksnightdo | berkdocksdo: BerkDocksCrane/BerkDocksCraneMesh; berkdocksnightdo: Crane/BerkDocksCraneMesh |
|  | `MazeBorkWallStatueBork` | 250 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkRoomPuzzleLG_Tidal/MazeBorkWallStatues; mazethawfestdo: PfMazeBorkRoomPuzzleLG_Boulder/MazeBorkWallStatues |
|  | `DSDreadfallVikingHeadB` | 246 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: DecorProps/DreadfallVikingHeadB1 |
|  | `TrackHWMushrooms` | 240 | 1 | _MainTex | trackdo14 | trackdo14: NoCLD/Mushrooms03; trackdo14: NoCLD/Mushrooms01 |
|  | `CentoteINTGreyRockAlbedo` | 238 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02FlowerRoom/FlowerRoomCave |
|  | `FarmDFRedDeathTailVertabrae` | 236 | 1 | _MainTex | farmingdreadfalldo | farmingdreadfalldo: Bones/RedDeathTailMesh |
|  | `GHFirePitAshes` | 232 | 6 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo, glacierislanddo | greathallschoolintdamageddo: PfGreatHallFirePitLong_01/FirePitMesh; greathallschoolintdo: PfGreatHallFirePitLong_01/FirePitMesh |
|  | `MazeDFWoodDecorA` | 232 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: PfMazeDFChickenRoom/WoodPlatforms; mazedreadfalldo: MazeDFRoomPuzzleTall/WoodPlatform |
|  | `VikingStatueAncestry_01a` | 223 | 1 | _MainTex | creditsdo | creditsdo: CreditsDraw/Entrance |
|  | `CenoteTempleBB` | 223 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCTemple/HCTempleMesh |
|  | `TitanIslandAltar` | 222 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandInt/Platform; titanislanddo: TitanIslandInt/FirePits |
|  | `WildernessWoodDecor` | 218 | 1 | _MainTex | hubwilderness01do | hubwilderness01do: HubWildernessDecor/BridgeBog; hubwilderness01do: HubWildernessDecor/WoodBridge01 |
|  | `MazeDFPlatform` | 216 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeRoomQuiz/DomeFloor |
|  | `WarlordBaseDirt` | 216 | 1 | _MainTex | openoceanwarlorddo | openoceanwarlorddo: PfOcean (1)/OceanMesh; openoceanwarlorddo: PfWarlordBaseIslandBG/Dirt |
|  | `MazeDFVikingHeadEntrance` | 215 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeDFRoomPuzzleTall/VikingHeadEntrance |
|  | `WarlordShipA03` | 213 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfWarlordShipA/WarlordShipMesh; glacierislanddo: PfWarlordShipA (1)/WarlordShipMesh |
|  | `SODWaterfallATex` | 213 | 2 | _MainTex | mazethawfestdo, mazesnoggletogdo | mazesnoggletogdo: NoCLD/Waterfall; mazethawfestdo: Water/Waterfalls |
|  | `TPConcreteWall` | 213 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPArena/ArenaWalls |
|  | `StableFuHuStoneDecorA` | 210 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: DragonStableFuHuINTDraw/EntranceStairs; dragonstablefuhuintdo: DragonStableFuHuINTDraw/Floor |
|  | `DoWTempleRuin09` | 206 | 3 | _MainTex | hubcenoteint01do, hubcenotedo, hubcenoteint02do | hubcenotedo: HCBridgePillar02/BridgePillar02_Top; hubcenotedo: HCEruptodonEntrance/EntranceUpperDecorMesh |
|  | `MazeDFFlightmareTorchTex` | 205 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeRoomQuiz/DFFlightmareWallTorchMesh |
|  | `HouseHiccupTex_01` | 198 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: HouseHiccup/HouseHiccupMesh; hubdragonsedgedo: HouseHiccup/WindMillA_Rotate |
|  | `ClubHouseInt_01` | 196 | 1 | _MainTex | declubhouseintdo | declubhouseintdo: ClubhouseINT/BackWall; declubhouseintdo: ClubhouseINT/DoorExit |
|  | `ReaperStartRoom` | 192 | 3 | _MainTex | auctionshipintdo, reaperintdo, sinkingboatintdo | auctionshipintdo: DCReaperStart/WoodTrim; auctionshipintdo: DCReaperStart/WoodWalls |
|  | `StableINTStoneDecorA` | 192 | 2 | _MainTex | dragonstableintdo, dragonstablefuhuintdo | dragonstablefuhuintdo: DragonStableFuHuINTDraw/ActiveDragonPlatform; dragonstableintdo: Entrance/EntranceStairs |
|  | `DEDebriCombo` | 192 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfDEDebris/WoodDebris01 |
|  | `BerkFarmRock` | 190 | 1 | _MainTex | berkfarmdo | berkfarmdo: BerkFarmDraw/RocksStreamA; berkfarmdo: BerkFarmDraw/RocksFarm |
|  | `MazeDFFlightmareStatueTex` | 190 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: PfMazeDFFlightmareStatue/MazeDFFlightmareStatueMesh; mazedreadfalldo: MazeDFRoomPuzzleSM/MazeDFFlightmareStatueArch |
|  | `MazeDFScoriaRockTex` | 190 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: MazeDFRoomMildew/MazeDFScoriaRock01; mazedreadfalldo: MazeDFRoomMildew/MazeDFScoriaRock04 |
|  | `BerkDocksCrane` | 188 | 2 | _MainTex | berkdocksdo, berkdocksnightdo | berkdocksdo: BerkDocksCrane/Base; berkdocksdo: BerkDocksCrane/BerkDocksCraneMesh |
|  | `HatcheryEnterance` | 184 | 2 | _MainTex | hubschooldo, hubschoolhiddenworlddo | hubschooldo: PfDragonHatcheryCliffPortal/DragonHatcheryCliffPortalMesh; hubschoolhiddenworlddo: PfDragonHatcheryCliffPortal/DragonHatcheryCliffPortalMesh |
|  | `RuinsDecorCombo` | 179 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: Ruins/Bridge; hubarcticintdo: GroncicleHouse/GroncicleHouseMesh |
|  | `HatcheryStoneB` | 178 | 3 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo, greathallschoolintdreamdo | greathallschoolintdamageddo: GreatHallSchoolINTDraw/BackSteps; greathallschoolintdamageddo: GreatHallSchoolINTDraw/Stairs |
|  | `CenoteTempleAA` | 169 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCTemple/HCTempleMesh |
|  | `DoWTempleRuin06` | 166 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCEruptodonEntrance/EntranceCliffFaceMesh; hubcenotedo: HCEruptodonEntrance/EntranceUpperDecorMesh |
|  | `BAFloorStone` | 166 | 1 | _MainTex | myroomintdo | myroomintdo: MyRoomINT/Floor; myroomintdo: MyRoomINT/Walkway |
|  | `Catapult` | 158 | 3 | _MainTex | berkdocksnightdo, hubdragonislanddo, hubdragonsedgedo | berkdocksnightdo: PfDECatapult/Base; hubdragonislanddo: Decor/ShoreWoodDecor |
|  | `MazeDFWoodDecorB` | 158 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: BaseRound/Track01; mazedreadfalldo: BaseRound/Track02 |
|  | `ReaperINTEnd` | 153 | 3 | _MainTex | auctionshipintdo, reaperintdo, sinkingboatintdo | auctionshipintdo: DCReaperEnd/WoodBeamsFront; auctionshipintdo: DCReaperEnd/ShipWallCurve |
|  | `HHMemoryPuzzleCombo` | 153 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Neck_J/Head_J; snoggletogmazedo: STSnowmanScareWheel02Mesh/STSnowmanScareWheel02Mesh |
|  | `ScorchMark` | 152 | 2 | _MainTex | hubschooldo, hubschoolhiddenworlddo | hubschooldo: InnerGroup/BlastPlane; hubschoolhiddenworlddo: InnerGroup/BlastPlane |
|  | `StableLavaMetalDecorA` | 151 | 1 | _MainTex | dragonstablelavaintdo | dragonstablelavaintdo: DragonStableLavaIntDO/Platform; dragonstablelavaintdo: PfStableLavaPlatform_04/StableLavaPlatformMesh |
|  | `WarlordIslandCageDoor` | 150 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: Metal/CageDoorFrame02; hubwarlordislanddo: Metal/CageDoorFrame01 |
|  | `DSDreadfallVikingHeadA` | 148 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: DecorProps/DSDreadfallVikingHead01Mesh |
|  | `HcTempleFloor` | 148 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCTemple/HCTempleMesh; hubcenotedo: HubCenoteIslandDraw/HCTemplePathwayMesh |
|  | `DoorZippleBack` | 148 | 2 | _MainTex | targetpracticedo, hublookoutdo | targetpracticedo: Doors/ZippleDoor; hublookoutdo: LookoutCraneNormal/BeamLg |
|  | `WallWood` | 147 | 2 | _MainTex | targetpracticedo, hubwarlordislanddo | targetpracticedo: PfTPWallWoodCurvedA/TPWallWoodCurvedAMesh; hubwarlordislanddo: PfTPWallWoodA_06/TPWallWoodAMesh |
|  | `SMEntranceDoor` | 147 | 3 | _MainTex | mazesnoggletogdo, mazespringdo, mazethawfestdo | mazesnoggletogdo: PfMazeSpringDoor (1)/Head; mazespringdo: PfMazeSpringDoor/Head |
|  | `HWNBINTStoneC` | 145 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: VioletPath01/StoneBlock_Violet01; hubhiddenworldnbintdo: VioletPath03/StoneBlock_Violet03 |
|  | `DoWTempleRuin01` | 144 | 2 | _MainTex | hubcenoteint02do, hubcenotedo | hubcenotedo: NOCLD/CaveIn_NOCLD; hubcenoteint02do: NOCLD/CaveIn_NOCLD |
|  | `CenoteBridges01` | 140 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCBridgePillar03/BridgePillar03_Top; hubcenotedo: HCBridgePillar01/BridgePillar01_Top |
|  | `TreeBark` | 139 | 6 | _MainTex | farmingdo, berkfarmdo, hublookoutdo | berkfarmdo: Trees/PineTree03; berkfarmdo: Trees/PineTree02 |
|  | `WEBoatOutCastDestroyedTex` | 139 | 1 | _MainTex | helheimsgatedo | helheimsgatedo: PfWEOutcastBoatComplete/WEBoatHullDestroyed |
|  | `WarlordBaseGranite` | 139 | 1 | _MainTex | openoceanwarlorddo | openoceanwarlorddo: PfWarlordBaseIslandBG/GraniteRock02; openoceanwarlorddo: PfWarlordBaseIslandBG/GraniteRock01 |
|  | `DeathSongIslandRockA` | 138 | 1 | _MainTex | hubdeathsongislanddo | hubdeathsongislanddo: CaveINT/CaveIntRock05; hubdeathsongislanddo: CaveINT/CaveIntRock04 |
|  | `DoorNadder` | 138 | 1 | _MainTex | targetpracticedo | targetpracticedo: Doors/NadderDoor |
|  | `FarmThawfestStatueBork` | 137 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Fountain/BorkStatueMesh |
| grass | `StableHWTerrainGrass_Alpha` | 136 | 1 | _MainTex | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: DragonStableHiddenWorldDraw/HWTerrainGrassBlue68; dragonstablehiddenworldintdo: Grass_NoCLD/HWGrass_09 |
|  | `PirateQueenShip_CageDoors` | 134 | 2 | _MainTex | openoceanvanaheimdo, piratequeenshipdo | openoceanvanaheimdo: PirateQueenShip/CageDoorTopRight; openoceanvanaheimdo: PirateQueenShip/CageDoorTopLeft |
|  | `HCDownspout` | 133 | 1 | _MainTex | hubcenotedo | hubcenotedo: HubCenoteIslandDraw/HCDownspout02; hubcenotedo: HubCenoteIslandDraw/HCDownspout01 |
|  | `FTUEPineBark` | 133 | 1 | _MainTex | hubftuedo | hubftuedo: Trees/PineTree02; hubftuedo: Trees/PineTree03 |
|  | `FarmDirtField` | 130 | 1 | _MainTex | berkfarmdo | berkfarmdo: FarmDecor/FarmAreaA |
|  | `AmberPile02` | 128 | 2 | _MainTex | dragonstableamberintdo, hubdeathsongislanddo | dragonstableamberintdo: DragonStableAmber/AmberChunk03; dragonstableamberintdo: DragonStableAmber/AmberChunk04 |
|  | `BerkStoneDecorComboUltra` | 127 | 1 | _MainTex | hubberkdo | hubberkdo: BerkDraw/StairsLarge; hubberkdo: BerkDraw/StairsSmall |
|  | `DarkDeepCavesBonePile` | 126 | 1 | _MainTex | darkdeepcavesdo | darkdeepcavesdo: PfDarkDeepCavesBonePile/PileOfBonesMesh; darkdeepcavesdo: DarkDeepBones/PileOfBonesMesh02 |
|  | `SMTunnelDirt` | 126 | 1 | _MainTex | mazespringdo | mazespringdo: PlatformRoom/CaveWall03; mazespringdo: WhisperingDeathRoom/WDRWalls |
|  | `AmberPile03` | 125 | 2 | _MainTex | dragonstableamberintdo, hubdeathsongislanddo | dragonstableamberintdo: DragonStableAmber/AmberChunk03; dragonstableamberintdo: DragonStableAmber/AmberChunk04 |
|  | `DefendersBoat` | 124 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: PfHCDefenderBoatIncredibleMachineGame/DefenderBoatIncredibleMachineGameMesh; hubdragonsedgedo: PfHCDefenderBoatCogGame/DefenderBoatCogGameMesh |
|  | `WarlordIslandArenaSkulls` | 124 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: HubWarlordIslandDraw/Skull02; hubwarlordislanddo: HubWarlordIslandDraw/Skulls01 |
|  | `CircleRing` | 121 | 2 | _MainTex | strunestone06mapdo, strunestone03mapdo | strunestone03mapdo: FloatRing01LOD0/Ring; strunestone06mapdo: FloatRing01LOD0/Ring |
|  | `CenoteINTIrisDoor` | 120 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: IrisCogGateRamp/IrisCogGateRampMesh; hubcenoteint01do: GearMaster/GearMasterMesh |
|  | `DoWArchwayB` | 117 | 3 | _MainTex | hubcenotedo, hubcenoteint01do, hubcenoteint02do | hubcenotedo: HCEruptodonEntrance/EntranceArchwayMesh; hubcenotedo: NOCLD/SpinningDoor_NOCLD |
|  | `HouseKull` | 116 | 1 | _MainTex | strunestone07mapdo | strunestone07mapdo: FSNFHouseALOD/FSNFHouseALODMesh |
|  | `DoorNightmare` | 115 | 1 | _MainTex | targetpracticedo | targetpracticedo: Doors/NightmareDoor |
|  | `StableLavaStoneDecor` | 113 | 1 | _MainTex | dragonstablelavaintdo | dragonstablelavaintdo: DragonStableLavaIntDO/StairsEntrance; dragonstablelavaintdo: DragonStableLavaIntDO/PenStairs |
|  | `Amber` | 112 | 2 | _MainTex | hubdeathsongislanddo, berkfarmdo | berkfarmdo: BerkFarmDeathsongNest/AmberChunksCliff; berkfarmdo: BerkFarmDeathsongNest/AmberChunksCrops |
|  | `OutcastBoat` | 112 | 2 | _MainTex | scuttleclawislanddo, glacierislanddo | glacierislanddo: PfOutcastBoat/OutcastBoatMesh; glacierislanddo: PfOutcastBoat (3)/OutcastBoatMesh |
|  | `WarlordIslandBaseDecorA` | 112 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: WarlordArea/Top |
|  | `FarmThawfestBorkFace` | 111 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Entrance/EntranceHeadBorktheBold |
|  | `VikingStatueScreamTex` | 110 | 2 | _MainTex | hublookoutdo, creditsdo | creditsdo: VikingStatueScreamA_LOD0(Clone)/VikingStatueScreamAMesh_LOD0; hublookoutdo: VikingStatueScreamA_LOD0(Clone)/VikingStatueScreamAMesh_LOD0 |
|  | `TorchTower` | 110 | 2 | _MainTex | hubberkdo, hubschoolhiddenworlddo | hubberkdo: PfTorchTower_02/TorchTowerMesh; hubberkdo: PfTorchTower_01/TorchTowerMesh |
|  | `RedDeathTailVertabrae` | 109 | 2 | _MainTex | hubdragonislanddo, piratequeenshipdo | hubdragonislanddo: RedDeathSkeleton/RedDeathSkeletonMesh; piratequeenshipdo: KrayfinShellIsland/SpineTail |
|  | `MazeDFRockShardA` | 109 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: PfMazeDFChickenRoom/RockShards |
|  | `GroncickleNestDestroyed` | 108 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: GroncickleNestDestroyed/GroncickleNestDestroyed_Mesh |
|  | `StableAmberBridgeCombo` | 107 | 1 | _MainTex | dragonstableamberintdo | dragonstableamberintdo: StableProps/Bridge03 |
|  | `AIWoodDecorCombo` | 104 | 3 | _MainTex | glacierislanddo, scuttleclawislanddo, hubauctionislandvanaheimdo | glacierislanddo: NOCLD/Stage (6); glacierislanddo: NOCLD/Stage (5) |
|  | `ArcticIslandDock` | 100 | 1 | _MainTex | hubarctic01do | hubarctic01do: IceGlacierArea/ArcticDock; hubarctic01do: IceGlacierArea/ArcticDockProps |
|  | `DowTempleRuin03` | 99 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02EscapeRoom/FloorHoleEntrance; hubcenoteint02do: CenoteINT02EscapeRoom/PillarBrokenWall |
|  | `GHStoneAltar` | 96 | 3 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo, greathallschoolintdreamdo | greathallschoolintdamageddo: GreatHallSchoolINTDraw/Altar; greathallschoolintdo: GreatHallSchoolINTDraw/Altar |
|  | `HCTempleRuinCombo02` | 92 | 1 | _MainTex | hubcenotedo | hubcenotedo: HubCenoteIslandDraw/CenoteEntrance; hubcenotedo: HCBridgeLift02/HCBridgeLift02Mesh |
|  | `Track18StoneWall` | 92 | 1 | _MainTex | trackdo18 | trackdo18: Cave/RuinsWall01 |
|  | `CatapultBoulder` | 88 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: CatapultBoulder01/CatapultBoulder01Mesh |
|  | `MazeIceWallTex` | 86 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfMazeIceWall (8)/MazeIceWallMesh; mazesnoggletogdo: PfMazeIceWall (6)/MazeIceWallMesh |
|  | `TPHallwayDecorA` | 86 | 1 | _MainTex | targetpracticedo | targetpracticedo: Top/HallwayFillerPieceFloorNC; targetpracticedo: PfTPHallwayA/WoodSupportBeams |
|  | `HWNBFormationCoralTex` | 85 | 1 | _MainTex | hubhiddenworldnbdo | hubhiddenworldnbdo: HWNBFormationCoral/HWNBFormationCoralMesh |
|  | `CenoteINTStoneWallAAlbedo` | 84 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: CenoteINTWaterRoom/WaterSpoutMechanismA1; hubcenoteint01do: CenoteINTWaterRoom/WaterSpoutMechanismA |
|  | `STWoodDoor` | 83 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Head_J/Ear_L_J; snoggletogmazedo: Terror_LightRoom/SpportBeam |
|  | `StableLavaStoneDecorC` | 81 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: DragonStableFuHuINTDraw/StairsEntrance02; dragonstablefuhuintdo: StableDecor/RockThrough |
|  | `HWNBINTStoneE` | 79 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: BluePath01/StoneBlock_Blue01; hubhiddenworldnbintdo: BluePath03/StoneBlock_Blue03 |
|  | `HHTunnelDirt` | 78 | 2 | _MainTex | hauntedhousedo, nightlightmazedo | hauntedhousedo: WhisperingDeathRoom/WhisperingDeathRoomMesh; hauntedhousedo: Tunnels/Tunnel08 |
|  | `DoWTempleRuin07` | 78 | 2 | _MainTex | hubcenoteint01do, hubcenoteint02do | hubcenoteint01do: CenoteINTTreasureRoom/Pillars04; hubcenoteint01do: CenoteINTTrapRoom/Pillars |
|  | `FishTrapDock` | 78 | 1 | _MainTex | hublookoutdo | hublookoutdo: CraneDraw/DragonHeads; hublookoutdo: LookoutCraneNormal/BeamLg |
|  | `DoorGronckle` | 78 | 1 | _MainTex | targetpracticedo | targetpracticedo: Doors/GronckleDoor |
|  | `CenoteINTEruptadonStatue_albedo` | 76 | 2 | _MainTex | hubcenoteint01do, hubcenoteint02do | hubcenoteint01do: PfCenoteINT01WaterSpoutCombo_02/EruptadonWaterSpoutHeads; hubcenoteint01do: PfCenoteINT01WaterSpoutCombo_01/EruptadonWaterSpoutHeads |
|  | `HWNBINTStoneB` | 75 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: OrangePath02/StoneBlock_Orange02; hubhiddenworldnbintdo: StoneBlock_Orange03/StoneBlock_Orange04 |
|  | `CenoteINTMemoryArchway` | 74 | 3 | _MainTex | hubcenoteint01do, hubcenotedo, hubcenoteint02do | hubcenotedo: PfHCEruptodonEntranceRoom/PillarWalls; hubcenoteint01do: CenoteINTMemoryRoomCavern/MemoryArchways |
|  | `TableLg` | 73 | 3 | _MainTex | strunestone01mapdo, hubwarlordislanddo, hubcenoteint01do | hubcenoteint01do: PfDWMRTableGreatHallSmDO/DWMRTableGreatHallSmMesh; hubwarlordislanddo: GreatHallTableLg/TableLgMesh |
|  | `StableBoulderDecorA` | 71 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: DragonStablesBoulderINTDraw/WellStone |
|  | `TitanLavaPit` | 71 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandWater/LavaPoolsB; titanislanddo: TitanIslandWater/LavaPoolsA |
|  | `MetalPlatformAlpha` | 70 | 1 | _MainTex | dragonstablelavaintdo | dragonstablelavaintdo: Center/Grill |
|  | `Basalt_Albedo` | 69 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: BasaltRock/BasaltMesh01; dragonstableboulderintdo: BasaltRock/BasaltMesh02 |
|  | `DWHouseSnotlout_Tex_B` | 69 | 1 | _MainTex | hubberknewdo | hubberknewdo: NBHouseSnotlout/DWHouseSnotloutMesh |
|  | `MazeDFVikingHeadA` | 69 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: HallwayRight/DSDreadfallVikingHead01Mesh |
|  | `MazeGreatHallCollums` | 69 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: Store/StoreWoodDecor; mazesnoggletogdo: MazeSnoggBWStore/ExitPillars |
|  | `DSLargeSkulls` | 65 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfWarlordShipA/DragonSkulls; glacierislanddo: PfWarlordShipA (1)/DragonSkulls |
|  | `GroncicleNestDes` | 65 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: PfGroncicleNestDes/GroncicleNestDesMesh |
|  | `GreatHallCollums` | 64 | 4 | _MainTex | dragonstablefuhuintdo, greathallschoolintdamageddo, greathallschoolintdo | dragonstablefuhuintdo: StableDecor/CenterPIllars; greathallschoolintdamageddo: GreatHallSchoolINTDraw/Pillars |
|  | `DEStoneRock` | 64 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: DecorProps/StonesFishlegs; hubdragonsedgedo: DecorProps/StonesAvatar |
|  | `LookoutPortalTex` | 64 | 2 | _MainTex | hubschooldo, hubschoolhiddenworlddo | hubschooldo: InnerGroup/LookoutPortalMesh; hubschooldo: InnerGroup/FarmDecor |
|  | `StableHWNBCoralRockTex` | 62 | 1 | _MainTex | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: DragonStableHiddenWorldDraw/Fungus_01; dragonstablehiddenworldintdo: TidepoolRock/Fungus_011 |
|  | `RuinsStone_Tex` | 62 | 1 | _MainTex | hubdeathsongislanddo | hubdeathsongislanddo: Ruins/DSRuinsWall; hubdeathsongislanddo: Ruins/DSRuinsHutsA |
|  | `DreadfallStableStoneA` | 61 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: Entrance/EntranceStairs2; dragonstabledreadfallintdo: DecorProps/StoneBase03 |
|  | `SMVinesCombo` | 61 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: CenoteINTMemoryRoomCavern/Vines01; hubcenoteint01do: CenoteINTMemoryRoomCavern/Vines03 |
|  | `StableLavaWoodBeams` | 60 | 1 | _MainTex | dragonstablelavaintdo | dragonstablelavaintdo: DragonStableLavaIntDO/BridgeMain; dragonstablelavaintdo: Center/Bridge02 |
|  | `HCTempleRuinCombo03` | 58 | 1 | _MainTex | hubcenotedo | hubcenotedo: HubCenoteIslandDraw/HCTemplePathwayMesh; hubcenotedo: HubCenoteIslandDraw/TempleDecor01 |
|  | `MazeWallWoodTrim` | 57 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: Store/StoreRoof; mazesnoggletogdo: MazeRoomQuiz/Root |
|  | `FSArcticSnow` | 57 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfFSArcticTunnelPlatform_3/SnowTop; mazesnoggletogdo: PfFSArcticTunnelPlatform_1/SnowTop |
|  | `HouseHiccupTex_02` | 56 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: HouseHiccup/HouseHiccupMesh |
|  | `DefendersTent` | 55 | 1 | _MainTex | hubcenotedo | hubcenotedo: DefendersTent/DefendersTentMesh |
|  | `HSMobileCombo04Snog` | 55 | 1 | _MainTex | hubschooldo | hubschooldo: HubSchoolTorchTowerMobile/TorchTowerMesh |
|  | `MazeIceDoors` | 55 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: RoomD_IceChop/MetalDoorFrame; mazesnoggletogdo: PfMazeIceDoor/MazeIceDoorMessh |
|  | `AmberBerkHouses` | 53 | 1 | _MainTex | dragonstableamberintdo | dragonstableamberintdo: DragonStableAmber/AmberChunk03; dragonstableamberintdo: DragonStableAmber/AmberNest07 |
|  | `SheepPenStage02` | 53 | 3 | _MainTex | scuttleclawislanddo, dragonstablefuhuintdo, glacierislanddo | glacierislanddo: SheepPen02/SheepPen02Mesh; scuttleclawislanddo: SheepPen02/SheepPen02Mesh |
|  | `CaveDirtTunnel` | 53 | 1 | _MainTex | hatcheryint02do | hatcheryint02do: WhisperingDeathArea/Tunnel |
|  | `StableWaterWoodDecorA` | 52 | 1 | _MainTex | dragonstablewaterintdo | dragonstablewaterintdo: StableDecor/WaterFlume04; dragonstablewaterintdo: StableDecor/WaterFlume02 |
|  | `HWNBINTStoneA` | 51 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: GreyPath03/StoneBlock_Grey03; hubhiddenworldnbintdo: GreyPath01/StoneBlock_Grey01 |
|  | `TreeBarkDull` | 51 | 1 | _MainTex | hubwilderness01do | hubwilderness01do: FallenTreeBridge/FallenTree |
|  | `MazeDFPumpkinScaryTex` | 50 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: HallwayRight/Pumpkin01; mazedreadfalldo: HallwayRight/Pumpkin03 |
|  | `SandbusterCavePropDebris` | 50 | 1 | _MainTex | sandbusterlairintdo | sandbusterlairintdo: PfSandbusterCavePropDebris_07/SandbusterCavePropDebrisMesh; sandbusterlairintdo: PfSandbusterCavePropDebris_04/SandbusterCavePropDebrisMesh |
|  | `DWHouseSnotlout_Tex_A` | 49 | 1 | _MainTex | hubberknewdo | hubberknewdo: NBHouseSnotlout/DWHouseSnotloutMesh |
|  | `FTUECaveRock` | 49 | 1 | _MainTex | hubftuedo | hubftuedo: FTUECave/CaveINT01; hubftuedo: FTUECave/CaveRocks01 |
|  | `WarlordIslandDoor` | 49 | 1 | _MainTex | hubwarlordislanddo | hubwarlordislanddo: MetalGatesDecor/MetalGate04; hubwarlordislanddo: MetalGatesDecor/MetalGate03 |
|  | `DSCampsiteComboA` | 48 | 6 | _MainTex | hubcenotedo, glacierislanddo, darkdeepdo | darkdeepdo: PfDSCampsite_DarkDeep/DSCampsiteProps; glacierislanddo: PfDSCampsite_DarkDeep/DSCampsiteProps |
|  | `GroncikleStatue` | 48 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: GroncicleStatue/GroncikleStatueMesh |
|  | `STWallWood` | 48 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Head_J/EyeLidUp_L_J; snoggletogmazedo: PfSTMazeWallA (2)/STMazeWallAMesh |
|  | `SnowMound` | 47 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: SnowMound/SnowMoundMesh |
|  | `FirePits01` | 47 | 1 | _MainTex | targetpracticedo | targetpracticedo: FirePit01/FirePitMesh |
|  | `Ruins2_Tex` | 46 | 1 | _MainTex | hubdeathsongislanddo | hubdeathsongislanddo: Ruins/DSRuinsHutA; hubdeathsongislanddo: Ruins/DSRuinsWall |
|  | `MazeBorkWoodDecorA` | 46 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkWarningSign_Tracker/Posts; mazethawfestdo: PfMazeBorkWarningSign_Tidal/Posts |
|  | `STMCloudPuzzleCombo` | 46 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: PfSTMemoryTileE/STMemoryTileEMesh; snoggletogmazedo: PfSTMemoryTileD/STMemoryTileBMesh |
|  | `HWCliffRockTex` | 45 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: RedPath02/StoneBlock_Red02; hubhiddenworldnbintdo: RedPath01/StoneBlock_Red01 |
|  | `DESquadPortal` | 44 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfBerkSquadPortal/SquadPortalBase; glacierislanddo: PfBerkSquadPortal (1)/SquadPortalBase |
|  | `MazeBorkFirePitAshes` | 43 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkRoomJunction_Tracker/FirePit; mazethawfestdo: PfMazeBorkRoomJunction_Tidal/FirePit |
|  | `DoWStructureA` | 42 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCExpansionExit/HCExpansionExitMesh; hubcenotedo: HCEruptodonEntrance/EntranceArchwayMesh |
|  | `StableLavaStoneDecorA` | 41 | 2 | _MainTex | dragonstablelavaintdo, dragonstableamberintdo | dragonstableamberintdo: StableProps/Entrance; dragonstablelavaintdo: Center/Mounts |
|  | `StablePenDecorA` | 40 | 2 | _MainTex | dragonstablewaterintdo, dragonstableintdo | dragonstableintdo: Pen01DecorA/Pen01DecorAMesh; dragonstablewaterintdo: StableDecor/Pen01DecorAMesh |
|  | `MazeDecorColorPadTexNoIcon` | 40 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: Wing_Wrist_L_J/WingFingC_01_L_J; mazesnoggletogdo: Head_J/Mouth_L_J |
|  | `DecorGroncklePumpkins` | 39 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: PfMazeDFGroncklePumpkins_02/DecorGroncklePumpkinsMesh; mazedreadfalldo: PfMazeDFGroncklePumpkins_01/DecorGroncklePumpkinsMesh |
|  | `STStogWinterPropsCombo02` | 38 | 1 | _MainTex | glacierislanddo | glacierislanddo: STStogWallA/STStogWallAMesh |
|  | `HouseBurned` | 37 | 1 | _MainTex | hubarctic01do | hubarctic01do: HouseBurned/HouseBurnedMesh |
|  | `FarmThawfestWallStatueBork` | 36 | 1 | _MainTex | farmingthawfestdo | farmingthawfestdo: Fountain/BorkWallStatue02; farmingthawfestdo: Fountain/BorkWallStatue01 |
|  | `DefenderBoatIM` | 36 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: PfHCDefenderBoatIncredibleMachineGame/DefenderBoatIncredibleMachineGameMesh; hubdragonsedgedo: PfHCDefenderBoatIncredibleMachineGame/IncredibleMachineShelveMesh |
|  | `MazeDFTempleRuinDecor01` | 36 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: HallwayLeft/RockRuble03; mazedreadfalldo: HallwayLeft/RockParts01 |
|  | `DoWTempleRuin04` | 35 | 2 | _MainTex | hubcenoteint02do, hubcenotedo | hubcenotedo: PfHCEruptodonEntranceRoom/Ruble; hubcenoteint02do: CenoteINT02FlowerRoom/Rubble03 |
|  | `DoWArchwayAlbedo` | 35 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: CenoteINTMemoryRoom/Archway2; hubcenoteint01do: CenoteINTMemoryRoom/Archway1 |
|  | `MazeBorkElevatorButton` | 35 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkHubElevatorButton/MazeBorkHubElevatorButtonMesh |
|  | `goldPile` | 35 | 1 | _MainTex | strunestone02mapdo | strunestone02mapdo: PfSTObjectiveMarkerGoldPile/GoldPile01 |
|  | `StableHWMushroomsBlueTEX` | 34 | 1 | _MainTex | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: Mushrooms/MushRoomsBlue_01; dragonstablehiddenworldintdo: Mushrooms/MushRoomsBlue_06 |
|  | `HatcheryStoneDecorCombo` | 34 | 2 | _MainTex | hatcheryint02do, hatcheryintdo | hatcheryint02do: HatcheryGateFrame/GateFrame; hatcheryintdo: HatcheryGateFrame/GateFrame |
|  | `MazeBorkLavaStatueTex` | 33 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: MazeBorkLavaStatue (30)/MazeBorkLavaStatueMesh; mazethawfestdo: MazeBorkLavaStatue (26)/MazeBorkLavaStatueMesh |
|  | `HatcheryStatueHead` | 32 | 2 | _MainTex | hatcheryintdm, hatcheryintdo | hatcheryintdm: AltarArea/StatueHeads; hatcheryintdo: AltarArea/StatueHeads |
|  | `ArcticPropsComboA` | 32 | 4 | _MainTex | openoceanvanaheimdo, piratequeenshipdo, hauntedhousedo | hauntedhousedo: Store/Props01; nightlightmazedo: Store/Props01 |
|  | `DoWEruptadonEntrance` | 32 | 1 | _MainTex | hubcenotedo | hubcenotedo: HCLandMark/HCLandMarkMesh; hubcenotedo: PfHCEruptodonEntranceRoom/EruptodonHead |
|  | `PirateQueenShipLogoMetal` | 32 | 1 | _MainTex | piratequeenshipdo | piratequeenshipdo: ClawRight/TriskelionSkullRight; piratequeenshipdo: ClawLeft/TriskelionSkullLeft |
|  | `TraderPostProps` | 30 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: Store_LOD0(Clone)/StoreProps (1) |
|  | `STComboA` | 29 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Head_J/EyeLidUp_L_J; snoggletogmazedo: Main_Root/Root_J |
|  | `FuHuFacadeCroodsTex` | 28 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: PfFuHuFacadeCroods/FuHuFacadeCroodsMesh |
|  | `CogStoneDesign_Albedo` | 28 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: PfCenoteINT02MachineGears/CogCMesh1; hubcenoteint02do: PfCenoteINT02MachineGears/CogDMain |
|  | `SOD10thStatueBase` | 28 | 1 | _MainTex | hubschooldo | hubschooldo: PfDWConceptTripleQueen/Base; hubschooldo: PfDWConceptRazorLord/Base |
|  | `STMazeCombo01` | 28 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Main_Root/Root_J; snoggletogmazedo: FinaleRoom/FinaleSTDecor |
|  | `DarkDeepDirtA` | 28 | 1 | _MainTex | stcurseofhgmap02do | stcurseofhgmap02do: DWDragonRoot/DirtMesh |
|  | `FuHuFacadeMadTex` | 27 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: PfFuHuFacadeMad/FuHuFacadeMadMesh |
|  | `CenoteINTRockLock` | 27 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: CenoteINTMachineRoom/RockLockBottom; hubcenoteint01do: CenoteINTWaterRoom/WaterSopoutConsole02 |
|  | `Chicken Coop Stage01c` | 27 | 2 | _MainTex | strunestone07mapdo, zipplebackislanddo | strunestone07mapdo: PfChickenPen01_old/ChickenCoop01Mesh; zipplebackislanddo: PfChickenPen01_old/ChickenCoop01Mesh |
|  | `HCJungleBush` | 26 | 1 | _MainTex | hubcenotedo | hubcenotedo: Hedge015/Hedge015Base; hubcenotedo: Hedge016/Hedge016Base01 |
|  | `MazeDFVikingHeadB` | 26 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: HallwayLeft/DreadfallVikingHeadB1 |
|  | `TitanIslandTorch` | 26 | 1 | _MainTex | titanislanddo | titanislanddo: TitanIslandTorch/TitanIslandTorchMesh |
|  | `RedDeathTailSpike` | 25 | 1 | _MainTex | hubdragonislanddo | hubdragonislanddo: RedDeathSkeleton/RedDeathSkeletonMesh |
|  | `StableAmberPropsCombo` | 24 | 1 | _MainTex | dragonstableamberintdo | dragonstableamberintdo: StableProps/WaterThrough04; dragonstableamberintdo: StableProps/WaterThrough03 |
|  | `StableDreadfallPropsCombo` | 24 | 1 | _MainTex | dragonstabledreadfallintdo | dragonstabledreadfallintdo: StableProps/WaterThrough04; dragonstabledreadfallintdo: StableProps/WaterThrough03 |
|  | `GreatHallLeaderBoardTex` | 24 | 2 | _MainTex | greathallschoolintdamageddo, greathallschoolintdo | greathallschoolintdamageddo: PfGreatHallLeaderBoard/GreatHallLeaderBoardMesh; greathallschoolintdo: PfGreatHallLeaderBoard/GreatHallLeaderBoardMesh |
|  | `LookoutFarmingProps` | 24 | 2 | _MainTex | hubschooldo, hubschoolhiddenworlddo | hubschooldo: InnerGroup/FarmDecor; hubschoolhiddenworlddo: InnerGroup/FarmDecor |
|  | `MazeSnogIceShardsAlpha` | 24 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: BWIce/IceShards01 |
|  | `StableHWMushroomsPurpleTEX` | 23 | 1 | _MainTex | dragonstablehiddenworldintdo | dragonstablehiddenworldintdo: Mushrooms/MushRoomsPurple_01; dragonstablehiddenworldintdo: Mushrooms/MushRoomsPurple_06 |
|  | `CenoteINT02Rock` | 23 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02DiveRoom/DiveRoomWalls07; hubcenoteint02do: CenoteINT02DiveRoom/DiveRoomWalls05 |
|  | `PillarsSnow` | 23 | 1 | _MainTex | hubschooldo | hubschooldo: InnerGroup/HatcheryGateway |
|  | `Pillars` | 23 | 1 | _MainTex | hubschoolhiddenworlddo | hubschoolhiddenworlddo: InnerGroup/HatcheryGateway |
|  | `DecorStatueNadderTex` | 23 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfDecorStatueNadderDO/Tail05_J; mazesnoggletogdo: PfDecorStatueNadder/DecorStatueNadderMesh |
|  | `StablePenGronkle` | 22 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: StableDecor/StableFacadesGronckle |
|  | `HHStonePillarB` | 22 | 2 | _MainTex | hauntedhousedo, nightlightmazedo | hauntedhousedo: TreasureRoom/MaskPodium; nightlightmazedo: TreasureRoom/MaskPodium |
|  | `DecorStatueZipplebackTex` | 22 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfDecorStatueZipplebackDO_1/DecorStatueZipplebackMesh; mazesnoggletogdo: PfDecorStatueZipplebackDO/DecorStatueZipplebackMesh |
|  | `DecorStatueGronckleTex` | 22 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfDecorStatueGronckleDO_1/DecorStatueGronckleMesh; mazesnoggletogdo: PfDecorStatueGronckleDO/DecorStatueGronckleMesh |
|  | `StablePenNadder` | 21 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: StableDecor/StableFacadesNadderMesh |
|  | `AIVThronePirateQueen` | 20 | 1 | _MainTex | hubauctionislandvanaheimdo | hubauctionislandvanaheimdo: AIVStormheartThrone/Throne |
|  | `DecorStatueNightmareTex` | 20 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfDecorStatueNightmareDO/DecorStatueNightmareMesh |
|  | `MazeWoodDecorSnog` | 20 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: Store/StoreWoodRailing; mazesnoggletogdo: MazeSnoggBWStore/WoodDecorPlatform02 |
|  | `MazeStorePropsComboA` | 20 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: MazeBorkRoomStore/Props01 |
|  | `FlagsandRope` | 20 | 2 | _MainTex | strunestone03mapdo, strunestone06mapdo | strunestone03mapdo: FinishLine/FlagsAndRope; strunestone06mapdo: FinishLine/FlagsAndRope |
|  | `DragonCageCovered` | 19 | 1 | _MainTex | hubftuedo | hubftuedo: CageCovered/DragonCageCoveredMesh; hubftuedo: PfDragonCageCovered2/DragonCageCoveredMesh |
|  | `TidepoolWater` | 19 | 1 | _MainTex | shipgraveyarddo | shipgraveyarddo: ShipwreckTidePool/TidePoolWater02; shipgraveyarddo: ShipwreckTidePool/TidePoolWater01 |
|  | `ScienceWaterMachine` | 17 | 1 | _MainTex | berkfarmdo | berkfarmdo: BerkFarmMill/WaterWheel |
|  | `HWNBClimbTex` | 17 | 1 | _MainTex | hubhiddenworldnbintdo | hubhiddenworldnbintdo: HWNBINTClimbArea/ClimbArea_01 |
|  | `MazeBorkWarningSignWood` | 17 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfMazeSnogGoalSign_Sheep/PfSTWordTileE (8); mazesnoggletogdo: PfMazeSnogGoalSign_Owl/STWordTileE |
|  | `MyRoomWallsWoodA` | 17 | 1 | _MainTex | myroomintdo | myroomintdo: MyRoomINT/Walls; myroomintdo: MyRoomINT/DragonHut |
|  | `STOrnament` | 17 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: PfSTOrnament02/STOrnamentMesh; snoggletogmazedo: PfSTOrnament01/STOrnamentMesh |
|  | `DESquadPortalCombo01` | 16 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfBerkSquadPortal/SquadPortalBase; glacierislanddo: PfBerkSquadPortal (1)/SquadPortalBase |
|  | `HouseBath` | 15 | 1 | _MainTex | berkfarmdo | berkfarmdo: BerkFarmMill/MillHouse |
|  | `StablePenZippleBack` | 15 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: StableDecor/StableFacadesZipplebackMesh |
|  | `LavaSchoolSymbol` | 15 | 1 | _MainTex | dragonstablelavaintdo | dragonstablelavaintdo: DragonStableLavaIntDO/Platform |
|  | `IgneousMetamorphicRock` | 15 | 1 | _MainTex | hubdragonislandintdo | hubdragonislandintdo: RockFormation/RockFormationMesh |
|  | `MazeWoodDecorA` | 15 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: SFX_MazeEntrance/RingWall01; mazesnoggletogdo: MazeRoomJunction/MainRoot |
|  | `PineBark` | 14 | 1 | _MainTex | hubarctic01do | hubarctic01do: Trees/PineTreeLarge |
|  | `WhisperingDeathHole01` | 14 | 1 | _MainTex | hubberkdo | hubberkdo: BerkCaveHole/BerkCaveHoleMesh |
|  | `Chicken Coop Stage02` | 14 | 1 | _MainTex | hublookoutdo | hublookoutdo: ChickenCoop02/ChickenCoop02Mesh |
|  | `ArenaFrenzyPortal` | 14 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: DragonTacticsEntrance/DragonTacticsPortalArchway |
|  | `FuHuFacadeElDoradoTex` | 13 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: PfFuHuFacadeElDorado/FuHuFacadeElDoradoMesh |
|  | `Barrel` | 13 | 1 | _MainTex | dragonstablewaterintdo | dragonstablewaterintdo: StableDecor/Barrel |
|  | `StableWaterPenDecorA` | 13 | 1 | _MainTex | dragonstablewaterintdo | dragonstablewaterintdo: StableDecor/Archway02 |
|  | `SchoolBuildingRoofDamaged` | 13 | 1 | _MainTex | greathallschoolintdamageddo | greathallschoolintdamageddo: Hole/HoleDamage |
|  | `MazeIceBlockTex` | 13 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: TailEnd_L_J/IceBlockMesh (1); mazesnoggletogdo: PfMazePlatformIceBlock/GarlandShield05 |
|  | `FuHuFacadePandaTex` | 12 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: PfFuHuFacadePanda/FuHuFacadePandaMesh |
|  | `STArcticIceShardsAlpha` | 12 | 1 | _MainTex | glacierislanddo | glacierislanddo: PfSTArcticLayout01/IceShards02 |
|  | `HatcheryPropsDecor` | 12 | 2 | _MainTex | hatcheryintdm, hatcheryintdo | hatcheryintdm: EntranceLobby/CaveEntrance; hatcheryintdo: EntranceLobby/CaveEntrance |
|  | `MazeDFStorePropsComboA` | 12 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: NOCLD/PropsCombo |
|  | `MazeBorkStrikeRoomRod` | 12 | 1 | _MainTex | mazethawfestdo | mazethawfestdo: PfMazeBorkStatueRod_Pushable03/MazeBorkStatueRodMesh; mazethawfestdo: PfMazeBorkStatueRod_Pushable02/MazeBorkStatueRodMesh |
|  | `MessageBoard` | 12 | 1 | _MainTex | targetpracticedo | targetpracticedo: TPMessageBoard/MessageBoard |
|  | `RockWell` | 11 | 1 | _MainTex | dragonstableboulderintdo | dragonstableboulderintdo: StableDecor/RockWellMesh |
|  | `DinoRibsCroods` | 11 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: PfDinoRibsCroods/DinoRibsCroodsMesh |
|  | `ArchaeologistTent` | 11 | 1 | _MainTex | hubcenotedo | hubcenotedo: Campsite/ArchaeologistTent |
|  | `DoWThorne` | 11 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02PlatformRoom/RoomBArches |
|  | `DEElevatorCombo` | 11 | 1 | _MainTex | hubdragonsedgedo | hubdragonsedgedo: Elevator/Boiler |
|  | `TPWallWood` | 11 | 1 | _MainTex | hubtrainingdo | hubtrainingdo: TrainingArea/TPBackWall |
|  | `MazeSnogIceBlockTex` | 11 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: STWordTileEMesh/PfMazePlatformIceCubeBlock_17; mazesnoggletogdo: PfMazePlatformIceBlock03/IceBlockMesh |
|  | `SCBreakableIceA` | 11 | 1 | _MainTex | scuttleclawislanddo | scuttleclawislanddo: ScuttleclawIslandDraw/FlightmareIceChunks |
|  | `STWordPuzzleCombo` | 11 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: Leg_R_J/Knee_R_J; snoggletogmazedo: Leg_L_J/Knee_L_J |
|  | `PumpkinScary` | 11 | 1 | _MainTex | stdreadfall02mapdo | stdreadfall02mapdo: PumpkinScary/PumpkinScaryMesh |
|  | `StablePenDecorB` | 10 | 1 | _MainTex | dragonstableintdo | dragonstableintdo: Pen02DecorA/Pen02DecorAMesh |
|  | `CenoteINT02RuinsDecorA` | 10 | 2 | _MainTex | hubcenotedo, hubcenoteint02do | hubcenotedo: PfHCEruptodonEntranceRoom/Symbol; hubcenoteint02do: CenoteINT02EntranceRoom/Symbol |
|  | `CenoteINTGateA` | 10 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: PfCenoteINT02GeyserPlatform/CenoteINt02GeyserPlatformMesh; hubcenoteint02do: PfCenoteINtGateA_04/GateAFrame |
|  | `ShelfTex` | 10 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02MachineRoom/ShelfMesh |
|  | `RuinsVikingStatue_Tex` | 9 | 1 | _MainTex | hubarcticintdo | hubarcticintdo: RuinsVikingStatue/RuinsVikingStatueMesh |
|  | `MazeWallSnow` | 9 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: TunnelD/IceWalls |
|  | `SnoggletogTreeLanternsTex` | 9 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfSTWordTileF (4)/PfSTWordTileH (18) |
|  | `MyRoomINTCombo` | 9 | 1 | _MainTex | myroomintdo | myroomintdo: MyRoomINT/DragonHut; myroomintdo: MyRoomINT/Pillars |
|  | `FishingDock` | 8 | 1 | _MainTex | berkfarmdo | berkfarmdo: PfFishingDock/FishingDockMesh |
|  | `FSTDSeaRockA` | 8 | 1 | _MainTex | fsthunderdrumdo | fsthunderdrumdo: PfFSTDDetailRockA |
|  | `SvensFarmSign` | 8 | 1 | _MainTex | hubberkdo | hubberkdo: BerkFarmSign/BerkFarmSignMesh |
|  | `IceBlastsDiffuse` | 8 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfIceBerg/IceBergMesh |
|  | `DragonRootLOD0` | 8 | 1 | _MainTex | stcurseofhgmap02do | stcurseofhgmap02do: DWDragonRoot/DWDragonRootMesh |
|  | `ClubHouseInt_02` | 7 | 1 | _MainTex | declubhouseintdo | declubhouseintdo: ClubhouseINT/DoorExit |
|  | `VikingStatueAncestryD` | 7 | 1 | _MainTex | mazespringdo | mazespringdo: SMVikingStatueA/VikingStatueAncestryD; mazespringdo: Tunnels/VikingStatueAncestryD1 |
|  | `DivingBell_Albedo` | 7 | 1 | _MainTex | shipgraveyarddo | shipgraveyarddo: PfUWSwimDivingBell/DivingBellMain |
|  | `STStonePillarB` | 7 | 1 | _MainTex | snoggletogmazedo | snoggletogmazedo: FinaleRoom/MaskPodium |
|  | `StoneFloor` | 6 | 1 | _MainTex | creditsdo | creditsdo: CreditsDraw/CaveEntrance |
|  | `FuHuFacadeShreck` | 6 | 1 | _MainTex | dragonstablefuhuintdo | dragonstablefuhuintdo: PfFuHuFacadeShrek/FuHuFacadeShreckMesh |
|  | `CenoteINTEruptodonCalendar_Albedo` | 6 | 1 | _MainTex | hubcenoteint01do | hubcenoteint01do: TreasureRooms/PfCenoteINTEruptodonCalendar_02 |
|  | `CrudeShelter_02Tex` | 6 | 1 | _MainTex | hubwilderness01do | hubwilderness01do: PfCrudeShelter/CrudeShelterMesh |
|  | `DSCampsiteComboAMud` | 6 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: Campsite/CampsiteProps |
|  | `CenoteINTVinesCombo` | 5 | 1 | _MainTex | hubcenoteint02do | hubcenoteint02do: CenoteINT02FlowerRoom/FlowerRoomVines010 |
|  | `MazeDecorStoneDF` | 5 | 1 | _MainTex | mazedreadfalldo | mazedreadfalldo: TreasureRoom/ChestPlatform |
|  | `FSArcticStoneRuins` | 5 | 1 | _MainTex | mazesnoggletogdo | mazesnoggletogdo: PfFSArcticTunnelPlatform_1/Base |
|  | `SMPropsComboA` | 5 | 1 | _MainTex | mazespringdo | mazespringdo: FinaleRoom/Props01 |
|  | `WellStage02` | 5 | 1 | _MainTex | strunestone07mapdo | strunestone07mapdo: Well02/Well02Mesh |
