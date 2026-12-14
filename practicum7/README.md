# Practicum 7 | Three.js Interactive 3D Application

**Author**  Anak Agung Putu Arda Nareswara<br>
**NRP**  5025241074<br>
**Class**  B<br>
**Group**  10

Website  https://ardanareswara-computer-graphics.vercel.app

This practicum turns the Three.js scene from Practicum 6 into an interactive
application and a prototype for the UTS project. It includes a parent-child
hierarchy, a PBR material with live roughness and metalness controls, and an
animated GLB robot with fourteen clips. OrbitControls and raycasting support
camera movement, hover, and selection. The stage contains twelve experiments,
followed by eight challenge labs.

Start the development server from this folder.

```sh
npm install
npm run dev
```

Open the URL printed by Vite and pick Practicum 7 from the home page. From this
folder alone the dev server serves the page at the practicum7 path.

## Scene graph

```text
Scene
├── AmbientLight
├── DirectionalLight with shadows
├── Ground plane plus grid
├── Hierarchy Demo Group
│   ├── Body Mesh
│   │   ├── Head Mesh
│   │   └── Child Object Mesh
│   └── (registered as one selectable entity)
├── PBR Sphere Mesh
└── Imported GLB
    └── RootNode
        └── RobotArmature plus 74 nodes in total
```

## Hierarchy parent child

The hierarchy group contains a body, a head, and a small child box. The head
and box are children of the body, so the parent's transform affects both. The
Group X and Group rot Y sliders move and rotate the group. Child X moves only
the small box. A live panel shows the child's local and world positions. The
Log button prints both values to the console.

## GLB model

The page loads `RobotExpressive.glb` from `public/models`. It contains a
skinned robot, a bone hierarchy, fourteen animation clips, and three
materials. The loader keeps the model's hierarchy intact. A traversal enables
shadow casting and receiving on its meshes and counts 74 nodes and 14 meshes.
Raycast hits on child meshes select the robot's root object.

## Asset source

RobotExpressive was created by Tomas Laulhe and modified by Don McCurdy. It is
released under CC0 and comes from the three.js examples at tag r160. The
environment uses RoomEnvironment and PMREMGenerator, so it needs no image file.

## Animation clips used

The mixer creates actions for Idle, Walking, Running, Dance, Death, Sitting,
Standing, Jump, WalkJump, Yes, No, Wave, Punch, and ThumbsUp. Idle, Walking,
Running, and Dance loop. The other clips play once and stop on their final
pose. The stage selector crossfades between clips over 0.3 seconds. Lab A
switches Idle, Walking, and Running with buttons or keys 1, 2, and 3. Lab B
plays Wave once, then returns to Idle when the action finishes. `mixer.update`
uses delta time capped at `0.05` seconds.

## PBR material

MeshStandardMaterial is used on the sphere, hierarchy meshes, ground, gallery,
and environment lab. The stage has live roughness and metalness sliders. The
labs use preset values.

- Roughness 0.25 in the stage sphere, 0.1 and 0.5 and 0.9 across the gallery
  rows, 0.15 on the polished env lab sphere, and 0.9 on the matte one
- Metalness 0.1 in the stage sphere, 0 and 0.5 and 1 across the gallery
  columns, and 0.95 on the polished env lab sphere

## Interaction

- Drag orbits, scroll zooms, and right drag pans through OrbitControls with
  minDistance 3, maxDistance 25, minZoom 0.5, maxZoom 3, and a polar angle
  held above the horizon
- A click raycasts the interactive list and selection persists until the next
  click
- A drag never selects since the pointer gesture flag suppresses selection
  once travel passes 5 pixels, even when the pointer returns to the start
- The Recursive toggle shows why imported models need recursive intersection.
  With it off the robot child meshes fall out of reach while the primitives
  still select
- P switches between perspective and orthographic cameras. Position, target,
  and zoom carry across. Reset restores the perspective camera and its settings.
- E and Space toggle the environment and pause state. Buttons control the same
  settings.

## Hover and click feedback

Hover and selection use separate state. A hovered object scales to 1.06 and
returns to its base size when the pointer leaves. A selected object stays at
1.12, even during a later hover. The HUD shows the hovered and selected names,
the active clip, and the model's loading state. Lab F adds an emissive glow
using a separate material for each sphere.

## Environment

RoomEnvironment and PMREMGenerator provide `scene.environment`. The background
remains a flat navy colour. The Env button and E key toggle the environment so
the metal sphere's reflections are easy to compare. Lab H places a polished
sphere beside a matte one.

## Challenges done

Each challenge has its own canvas.

- A. Switch between Idle, Walking, and Running with crossfades
- B. Click plays the Wave gesture once then returns to Idle
- C. Show the selected object's name, position, rotation, scale, and material
- D. Build a hierarchical solar system with live world-position readouts
- E. PBR gallery with nine spheres across roughness rows and metalness columns
- F. Hover emissive with base colors stored in userData
- G. Selection rotation that spins only the selected shape with delta timing
- H. Toggle the environment with E and show its state in the HUD

## Debugging notes

- Model missing. Check that `public/models/RobotExpressive.glb` loads without a
  404 error.
- Model dark. Turn on the environment and directional light.
- Animation stopped. Check the clip action and `mixer.update` call.
- No robot shadow. Check mesh shadow flags and the renderer's shadow-map flag.
- Robot selection misses. Enable recursive raycasting for child meshes.
- Dark metal. Turn on the Env setting to restore its reflections.

## How the Three.js features work

The scene graph stores parent and child objects. A child inherits its
ancestors' transforms, so moving the robot's body also moves its arm and other
parts. Local position belongs to the object. World position includes its
ancestors. `getWorldPosition` shows the difference in the live readout. The
GLB file contains meshes, materials, textures, hierarchy, and animation.
`GLTFLoader` loads it asynchronously, and `AnimationMixer` advances its clips
with delta time. Raycasting turns the pointer position into a ray through the
camera and reports which objects it hits. Hover and selection use separate
state. The environment supplies reflections for the PBR materials.

## Reflection

The hierarchy demo helped me understand how a parent transform affects its
children. The local and world position readouts made that relationship easier
to see. I also learned how roughness, metalness, and environment lighting
change a material's appearance. Loading the robot required waiting for the
GLB callback before using its clips. One bug let an orbit drag select the
robot. A five-pixel gesture threshold fixed it. The mixer finish event returns
the Wave gesture to Idle without a timer.

## Where each requirement is met

The stage covers the module experiments. It uses a PerspectiveCamera,
antialiased renderer, ground, ambient and directional lights, and the full
shadow setup. A `THREE.Group` demonstrates parent-child transforms and world
positions. MeshStandardMaterial exposes roughness and metalness controls. The
robot loads through `GLTFLoader` and plays clips with `AnimationMixer`. A
Raycaster handles hover and selection, while the recursive toggle shows how
raycasting reaches child meshes. RoomEnvironment supplies reflections while
the background remains separate.
