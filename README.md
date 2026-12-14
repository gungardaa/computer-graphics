# Computer Graphics Practicum Portfolio

A collection of coursework in 2D canvas drawing, WebGL, 3D transforms and lighting, Blender modeling, Three.js, and Unity. The browser portfolio contains Practicum 1–7 and the midterm. Practicum 9–10 are Blender projects, and the final project opens separately in Unity.

## Project catalog

| Project | Main topics | Project files |
| --- | --- | --- |
| Practicum 1 | Canvas 2D primitives, coordinates, animation, mouse and keyboard input | [Report](practicum1/README.md) · [Page](practicum1/index.html) |
| Practicum 2 | WebGL2 buffers, shaders, primitive modes, animation and input | [Report](practicum2/README.md) · [Page](practicum2/index.html) |
| Practicum 3 | 2D transformation matrices, transform order, pivots, hierarchy and orbit | [Report](practicum3/README.md) · [Page](practicum3/index.html) |
| Practicum 4 | 3D camera, view and projection matrices, perspective/orthographic projection, depth testing | [Report](practicum4/README.md) · [Page](practicum4/index.html) |
| Practicum 5 | Normals, shading, lighting, texture sampling, filtering and wrapping | [Report](practicum5/README.md) · [Page](practicum5/index.html) |
| Practicum 6 | Three.js scene, geometry, materials, lighting, shadows and animation | [Report](practicum6/README.md) · [Page](practicum6/index.html) |
| Practicum 7 | Interactive Three.js scene, object hierarchy, PBR, animated GLB and raycasting | [Report](practicum7/README.md) · [Page](practicum7/index.html) |
| Practicum 9 | Blender modeling of a table lamp | [Report](practicum9/README.md) · [Blend file](practicum9/P09_10_Table-Lamp.blend) |
| Practicum 10 | UV mapping and PBR texturing for the lamp, plus a PBR model exploration | [Report](practicum10/README.md) · [Blend file](practicum10/P10_10_Table-Lamp.blend) |
| Midterm | Meteor Defense, a Three.js game with waves, weapons, abilities, effects and procedural audio | [Report](midterm/README.md) · [Page](midterm/index.html) |
| Final project | Pinehaven Cabin, a first-person Unity URP scene with interactive activity areas | [Project guide](Final%20Project/README.md) |

Practicum 1–7 and the midterm are part of the browser portfolio. Practicum 9–10 are Blender projects, and the final project is opened separately in Unity. Those three projects are not included in the website build.

## Run the browser portfolio

Install Node.js and npm, then run these commands from the repository root.

```sh
npm ci
npm run dev
```

Open the local URL printed by Vite. The home page links to Practicum 1–7 and the UTS midterm. Practicum 1–5 are static pages. Practicum 6, Practicum 7, and the midterm use Three.js modules served by Vite.

Run these commands to build and preview the production website.

```sh
npm run build
npm run preview
```

The build script assembles the browser portfolio in `deploy/`. `deploy/` is generated output and is ignored by Git.

## Open the Blender projects

Open `practicum9/P09_10_Table-Lamp.blend` or `practicum10/P10_10_Table-Lamp.blend` in Blender. Each folder has its own report and screenshots. Practicum 10 includes the UV and PBR texture files used by the lamp and a separate PBR exploration.

## Open the Unity final project

In Unity Hub, add the `Final Project` folder with Unity Editor `6000.6.11f1`, then open `Assets/Scenes/Cabin_Main.unity`. Press Play in the Editor to explore the scene. The [Final Project README](Final%20Project/README.md) explains the controls, requirements, assets, and design.

## Repository structure

```text
practicum1/ … practicum7/   Browser graphics assignments
practicum9/ practicum10/   Blender modeling and texturing
midterm/                   Three.js Meteor Defense game
Final Project/             Unity URP Pinehaven Cabin project
scripts/                   Browser portfolio build script
```
