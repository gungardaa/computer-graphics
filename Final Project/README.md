# Unity Interactive 3D Scene | Pinehaven Cabin

Pinehaven Cabin is a first-person scene about a small cabin and its surrounding recreation grounds. Visitors can explore the furnished cabin, follow connected paths, and try activities such as basketball, archery, fishing, and gardening. The scene was built with Unity and the Universal Render Pipeline.

## Project team

**Group**  10

| Member | Student number | Contribution |
| --- | --- | --- |
| Anak Agung Putu Arda Nareswara | 5025241074 | Sole group member. Scene design, Unity scene assembly, scripting, materials, lighting, interactions, and project documentation. |

## Project links

- **GitHub project**  [Computer Graphics repository](https://github.com/gungardaa/computer-graphics). The Unity project is in the `Final Project` folder.
- **Windows x86_64 build**  [Download ZIP](https://github.com/gungardaa/computer-graphics/releases/latest/download/PinehavenCabin_Windows_x64.zip)
- **Linux x86_64 build**  [Download ZIP](https://github.com/gungardaa/computer-graphics/releases/latest/download/PinehavenCabin_Linux_x86_64.zip)


## Concept and scene layout

The scene is a walkable cabin retreat. A path leads from the entrance gate past the clock tower to the cabin, with branches to the basketball court, archery range, greenhouse, fishing pond, fountain garden, backyard terrace, and pos ronda. Mountains, trees, distant houses, fog, and clouds extend the view beyond the grounds. The main scene starts at 07:00 and has a day and night cycle.

## Main features

| Area | Features |
| --- | --- |
| Cabin | Furnished interior, interactive doors, television, table lamp, and ceiling lights controlled by a wall switch. |
| Clock tower | Four clock faces that share the same world time as the cabin wall clock. |
| Basketball court | Fenced court with a gate, two hoops, a throwable ball, and a scoreboard that resets after leaving the court. |
| Archery range | Bow and arrow pickup, mouse aiming, five targets, a five-shot round, and a reset control. |
| Greenhouse | Tomatoes, lettuce, basil, and strawberries. The watering can can be refilled, used to water plants, and returned to its stand. |
| Fishing pond | Cast a rod from the dock and receive a fish or discarded-can catch notification. Wading slows the player. |
| Fountain garden | Interactive fountain, two usable swings, flower beds, benches, butterflies, lanterns, and night fireflies. |
| Backyard terrace | Interactive campfire and telescope. The telescope shows stars at night and birds during the day. |
| Pos ronda | Open shelter with an interactive hanging lamp. |

## Open and run the project

### Requirements

- Unity Hub
- Unity Editor 6000.6.11f1
- Windows for the supplied Windows build, or Linux x86_64 for the Linux build

The project uses the Universal Render Pipeline. Unity Package Manager reads the required packages from `Packages/manifest.json`.

### Steps

1. Add the `Final Project` folder to Unity Hub.
2. Open it with Unity Editor 6000.6.11f1 and let the project finish importing.
3. Open `Assets/Scenes/Cabin_Main.unity`.
4. Press Play. Click the Game view to capture the mouse if needed.

`Cabin_Main` is the enabled scene in Build Settings. `Cabin_Bake_Experiment` is a separate scene for examining the baked lighting example.

### Standalone builds

The [Windows ZIP](https://github.com/gungardaa/computer-graphics/releases/latest/download/PinehavenCabin_Windows_x64.zip) and [Linux ZIP](https://github.com/gungardaa/computer-graphics/releases/latest/download/PinehavenCabin_Linux_x86_64.zip) are published as GitHub Release assets. Extract the archive before running the player. Keep all files and the `PinehavenCabin_Data` folder together.

To run the Linux x86_64 build, open a terminal in the extracted folder and enter these commands.

```sh
chmod +x PinehavenCabin.x86_64
./PinehavenCabin.x86_64
```

The Linux build was created on Windows and has not been run on a Linux machine.

## Controls

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Look around and aim |
| Space | Jump |
| E or left mouse button | Interact, pick up an item, or use the targeted activity |
| N | Move the world time toward 20:00 or 08:00 |
| P | Toggle post-processing |
| Right mouse button | Hold to draw the bow and release to shoot |
| R | Reset the archery round while inside the range |
| Escape | Release the cursor or leave the telescope view |
| Window close button or OS quit shortcut | Close the standalone build |

One full in-game day takes 24 real hours while the scene is running. Press N to move smoothly toward 20:00 during the day or 08:00 at night. The transition takes three seconds. The normal clock then continues from the new time.

## Graphics techniques

### Scene composition and 3D assets

The scene uses a first-person camera and a `CharacterController` to keep the player on the ground and outside collidable structures. Paths guide the player between areas. The cabin, activity zones, surrounding scenery, and sight lines form one connected environment.

The project combines the imported Clean & Cozy modular home pack with other external assets and geometry generated by Unity Editor tools. The clock tower, court, paths, gate, greenhouse, pond, garden, and many background elements are built or assembled in the project.

The table lamp is the project's Blender model contribution. Its original model was made in Practicum 9, then UV mapped and PBR textured in Practicum 10. The Blender source is [`P10_10_Table-Lamp.blend`](../practicum10/P10_10_Table-Lamp.blend), and the Unity project includes its FBX at `Assets/Art/Models/P10_10_Table-Lamp.fbx`. The Practicum 10 report documents the UV work and PBR maps from ambientCG.

![Blender table lamp with PBR materials](../practicum10/screenshots/14_final-pbr.png)

### Materials and texturing

The project uses URP/Lit materials for surfaces that respond to local lighting. The interior has a Lit material based on the house pack's existing color atlas. This lets the ceiling and table lights illuminate the room while leaving the source pack material unchanged.

Generated wood, stone, gravel, roof, and water materials use procedural color patterns. Generated wood and stone surfaces include normal maps. Metallic and smoothness values are set by material to distinguish surfaces such as wood, stone, glass, and metal. Texture scale and tiling are adjusted in the scene tools. The pond water and fountain share water textures, including a normal map.

External asset sources and the licenses recorded for them are listed in [`ASSET_SOURCES.md`](ASSET_SOURCES.md).

### Lighting and baked-lighting experiment

The main scene uses a moving Directional Light for the sun and moon, Point Lights for local illumination, and Spot Lights for focused lighting. Interior lights, the television, the campfire, the fountain, the gate, the clock faces, and the activity areas provide supporting or accent light. Outdoor lights dim during the day and brighten at night.

The continuous day and night cycle takes 24 real hours. Pressing N starts a three-second transition to evening or morning. The tower and wall clocks read the same time as the sun. Day and night changes in `Cabin_Main` use real-time lighting and do not rebake lightmaps.

`Cabin_Bake_Experiment` is a separate mixed-lighting experiment. It contains baked lighting for selected static ground and path surfaces. The saved lightmaps stay fixed when the time changes. This keeps the real-time day and night demonstration separate from the baked-lighting example.

### Post-processing and camera

The main camera is first person. A Global Volume applies Tonemapping, Color Adjustments, Bloom, and Vignette. Press P during play to compare the image with post-processing enabled and disabled. Depth of Field is present in the profile but disabled in the saved configuration.

### Shader Graph

The project includes two custom Shader Graphs used by scene objects.

| Shader Graph | Visual effect and exposed parameters | Project file |
| --- | --- | --- |
| `SG_FireflyGlow` | Pulsing green abdomen glow. The exposed `GlowColor` drives Base Color and Emission on 71 firefly glow objects. | `Assets/Art/Generated/WorldPolish/SG_FireflyGlow.shadergraph` and `M_FireflyGlow.mat` |
| `SG_PondWater` | Pond surface with exposed `WaterColor` and `BumpMap` inputs. The pond material uses a normal map. `PondWaterAnimator` scrolls the normal texture at runtime. | `Assets/Art/Generated/WorldPolish/SG_PondWater.shadergraph` and `M_PondWater.mat` |

![Firefly Shader Graph, with GlowColor connected to Base Color and Emission](Documentation/ShaderProfiler/SG_FireflyGlow.png)

![Pond water Shader Graph with its color and normal-map inputs](Documentation/ShaderProfiler/SG_PondWater.png)

### Visual effects

The scene uses Unity Particle Systems for continuous and interaction-driven effects. The campfire uses flame, spark, and smoke particles with a flickering Point Light. The fountain uses continuous water jets and mist. The watering can emits a short burst of water particles when the player waters a plant. The campfire and fountain effects respond to interaction, and watering triggers the spray and plant response.

Night fireflies, glowing lamps, and emissive materials add smaller ambient effects. Firefly groups are hidden during daytime and enabled at night. Each firefly has a visible 3D thorax, head, and wings made from shared meshes, with a smaller Shader Graph glow behind the body. `FireflyWander` animates the flight, facing, and pulse. The firefly body and wing renderers do not cast shadows. The fountain uses a scrolling water material for its surface motion.

![Garden firefly glow and night lighting during play](Documentation/ShaderProfiler/Fireflies_Night_Close.png)

### Interactions

The shared interaction system casts a ray from the center of the camera and displays a prompt for the targeted object. At least three distinct interaction types are present.

- Toggle interactions control doors, lamps, switches, the television, campfire, and fountain.
- Item interactions let the player pick up and return the basketball, bow, arrows, fishing rod, and watering can.
- Activity interactions handle basketball scoring, archery shots, fishing, plant watering, and using the swings and telescope.
- The N key changes the time of day and updates the sun, clocks, sky, ambient light, and exterior lighting.

## Current performance notes

The project uses a few settings to limit rendering work.

- Generated objects reuse shared materials where possible.
- `MaterialPropertyBlock` changes per-object emission without creating a new material for each change.
- Particle systems have maximum particle counts and particle renderers do not cast shadows.
- Many small outdoor lights do not cast real-time shadows.
- Separate PC and Mobile URP assets and quality settings are included. The active PC URP asset uses these shadow settings.

| Setting | Before | After | Expected visual trade-off |
| --- | ---: | ---: | --- |
| Shadow distance | 60 m | 45 m | Shadows stop sooner for distant objects. |
| Main light shadow cascades | 4 | 2 | Less cascade work, with less precise shadow transitions at distance. |
| Main light shadow resolution | 2048 | 1024 | Softer, less detailed shadow edges. |
| Additional light shadow atlas | 4096 | 2048 | Lower detail for local-light shadows. Unity also reduced punctual shadow resolution to fit the atlas. |

### Individual shadow tests

Each isolated run changes one shadow setting and records 300 frames in Editor Play Mode. The table covers frames 30–299, leaving out the first 30 startup frames. Main Thread Active Time comes from Unity Profiler. A 60 FPS target allows 16.67 ms per frame. The project is uncapped (`Application.targetFrameRate = -1`, `vSyncCount = 0`).

| Profile | Change from baseline | Main Thread Active Time mean | Median | p95 | Frames over 16.67 ms |
| --- | --- | ---: | ---: | ---: | ---: |
| Baseline | 60 m, 4 cascades, 2048 main map, 4096 additional atlas | 10.471 ms | 10.367 ms | 12.334 ms | 1 / 270 |
| Shadow distance | 45 m only | 11.835 ms | 11.737 ms | 13.499 ms | 3 / 270 |
| Main light cascades | 2 only | 11.376 ms | 11.226 ms | 13.170 ms | 1 / 270 |
| Main shadow resolution | 1024 only | 11.931 ms | 11.657 ms | 14.456 ms | 1 / 270 |
| Additional shadow atlas | 2048 only | 12.292 ms | 11.990 ms | 14.964 ms | 3 / 270 |
| All four changes | 45 m, 2 cascades, 1024 main map, 2048 additional atlas | 10.927 ms | 10.753 ms | 12.756 ms | 1 / 270 |

In these single captures, none of the isolated changes lowered median Main Thread Active Time. With all four changes together, the median was 3.7% higher than baseline. The p95 stayed below the 16.67 ms budget in every profile, but this Editor run does not demonstrate a main-thread performance gain from the shadow changes. Treat these figures as a comparison of the captured runs, not as a repeatable build benchmark.

GPU Frame Time is not used for the conclusion because the counter returned zero in 7.4–15.6% of analyzed frames, depending on the profile. The measurements were taken in the Editor and include Editor overhead. The saved Game View images are 1280×720 exports. The rendered Game View resolution was not fixed during capture.

The firefly body and wing renderers were added after these Profiler captures, so the timings below do not include their nighttime rendering cost.

The screenshot shows the Unity Profiler with the combined four-setting capture loaded.

![Unity Profiler showing the combined shadow-settings capture](Documentation/ShaderProfiler/Profiler_AllFour.png)

- **Device** Lenovo 83E3, AMD Ryzen 7 8845HS, Radeon 780M
- **Unity version** 6000.6.11f1
- **Profile mode** Windows Editor, Play Mode, PC quality profile
- **Frame range** Frames 30–299 of each 300-frame capture, 270 frames analyzed
- **Resolution** Exported Game View images are 1280×720. Render target resolution was not fixed.

## Screenshots

Scene screenshots are in `Documentation/WorldPolish/`. Shader Graph, Profiler, and nighttime firefly screenshots are in `Documentation/ShaderProfiler/`. `ProfilerCaptures/` contains the exported Game View PNGs used in the comparisons. Git ignores the large raw Profiler `.data` captures, their `.bc7` data, and `.highlights` sidecars. The measurements and comparison method are documented above.

![Cabin exterior in daylight](Documentation/WorldPolish/day_cabin.png)

![Town clock tower at night](Documentation/WorldPolish/night_clock.png)

![Fountain garden in daylight](Documentation/WorldPolish/day_garden.png)

## Project files

| Path | Contents |
| --- | --- |
| `Assets/Scenes/` | Main scene and baked-lighting experiment |
| `Assets/Scripts/` | Player, interactions, lighting, clocks, and activity systems |
| `Assets/Editor/` | Scene builders, polish tools, and validation tools |
| `Assets/Art/Generated/` | Generated models, materials, and textures |
| `Packages/` | Unity package manifest and lock file |
| `ProjectSettings/` | Unity project and build settings |
| `Documentation/WorldPolish/` | Scene screenshots and play-check notes |
| `Documentation/ShaderProfiler/` | Shader Graph, Profiler, and nighttime firefly screenshots |
| `ProfilerCaptures/` | PNG evidence for the baseline, isolated-setting, and combined profiles. Raw binary capture files are local only. |
| `AgentScripts/` | Basketball court builder |
