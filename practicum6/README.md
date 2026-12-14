# Practicum 6 | Three.js Mini 3D Scene

**Author** Anak Agung Putu Arda Nareswara
**NRP** 5025241074
**Class** B

Website  https://ardanareswara-computer-graphics.vercel.app

This practicum uses Three.js to build on the WebGL work from Meetings 2–5. The
main stage has a Lambert cube, a Phong sphere, and a Lambert ground plane. An
AmbientLight and DirectionalLight illuminate the scene, while the render loop
uses delta time. The toolbar contains eleven trials, followed by eight
challenge labs.

Start the development server from this folder.

```sh
npm install
npm run dev
```

Build the static preview with this command.

```sh
npm run build
```

## Scene description

The background colour is `0x0b1020`. The PerspectiveCamera has a 60-degree
field of view, a `0.1` near plane, and a `100` far plane. It starts at `4 3 6`
and looks toward `0 0.5 0`. The cube sits at `-1.2 0.6 0` and rotates on two
axes. The sphere sits at `1.4 0.75 0`, rotates, and bobs on a sine wave. A
`10 by 10` ground plane receives shadows.

## Geometry list

- BoxGeometry `1 1 1` for the cube
- SphereGeometry `0.7` with Low `8 6`, Medium `32 16`, and High `64 32` detail
- PlaneGeometry `10 10` rotated flat for the ground
- CylinderGeometry, ConeGeometry, and TorusGeometry in Challenge A

## Material list

- MeshBasicMaterial in cyan for the no light path
- MeshLambertMaterial in cyan for diffuse surfaces
- MeshPhongMaterial in blue with shininess `60` for the highlight path
- MeshNormalMaterial for the orientation paint trial

## Light list

- AmbientLight in white at `0.35` for flat base lift
- DirectionalLight in white at `2.0` from `3 5 2` for aimed shading

## Shadow setup

Shadows need four settings enabled. The renderer must create a shadow map, the
light must cast shadows, the cube and sphere must cast them, and the ground
must receive them. The shadow camera covers `-5 5 5 -5`, with near `0.5` and
far `20`. The default map is `1024` pixels. Challenge E compares `512`, `1024`,
and `2048` pixel maps.

## Animation made

The cube rotates at `0.8` radians per second on Y and `0.35` on X. The sphere
rotates at `0.5` on Y and bobs around height `0.75` with amplitude `0.15` and
rate `2`. Challenge D moves its light along a circle with radius `4`. Motion
uses delta time, capped at `0.05` seconds per frame.

## Challenges done

Each challenge has its own canvas.

- A. Compare cylinder, cone, and torus geometry
- B. Compare four materials on matching spheres
- C. Switch to an orthographic camera and resize its frustum
- D. Move a light along a circular path
- E. Compare three shadow-map sizes
- F. Display camera position, object and triangle counts, FPS, and materials
- G. Pause the scene with Space
- H. Move the cube with the arrows and rotate it with Q and E

## Keyboard controls

Controls affect the focused canvas. Click it or tab to it first.

- Space pauses the Main Stage and Lab G
- P flips Lab C across perspective and ortho
- Arrows glide the Lab H cube on the ground plane
- Q and E rotate the Lab H cube

## Trial notes

- T1. The three calls match their hand-written WebGL versions in the map table.
- T2. More sphere segments smooth the rim and increase the vertex count.
- T3. Basic stays bright without lights. Lambert darkens.
- T4. Normal material colours the surface by direction and needs no light.
- T5. Phong creates a sharper highlight than Lambert.
- T6. Sliders change transforms without editing the vertex buffer.
- T7. Directional presets move the focused light. Ambient light affects every face.
- T8. Disabling any shadow setting breaks the shadow chain.
- T9. FOV `35` narrows the view. FOV `90` widens it and distorts the edges.
- T10. Turning off the projection update makes the image stretch on resize.
- T11. A fixed time step looks uneven across displays. Delta time keeps motion steady.

## Debugging notes

- Dark object. Turn on the lights and use a material that responds to light.
- No shadow. Check the renderer, light, caster meshes, and receiving ground.
- Stretched image. Check the aspect ratio, projection matrix, and canvas size.
- Black photo texture. This practicum uses procedural colour instead.
- Jerky spin. Check that delta time is active and capped at `0.05`.

## Understanding

Three.js handles the WebGL setup, but the same concepts still apply. A
BufferGeometry stores positions, normals, and UVs. Materials define how each
mesh is shaded, and the scene groups the objects for the camera and renderer.
PerspectiveCamera uses its field of view, aspect ratio, and near and far planes
to create the view. Geometry and material combine with position, rotation, and
scale to form each model matrix. AmbientLight brightens every face.
DirectionalLight gives Lambert and Phong materials a clear light direction.
Shadows work only when the renderer, light, meshes, and ground are configured
together. The render loop uses `requestAnimationFrame`, delta time, and resize
updates to keep the scene moving and the image proportionate.

## Analysis

- A. A Mesh combines geometry and material while Three.js handles the WebGL calls.
- B. Basic ignores lights. Lambert uses diffuse lighting.
- C. More segments make a sphere smoother and increase its rendering cost.
- D. Transform controls update the model matrix, not the geometry.
- E. Shadows require a map, a casting light, casting meshes, and a receiver.
- F. The projection matrix must be updated when the canvas aspect ratio changes.

## Reflection

Writing WebGL by hand helped me understand how buffers, shaders, and matrices
work. Three.js made it quicker to assemble a scene from meshes. Comparing
materials showed how each responds to light, and sphere segment counts linked
the smooth surface to its underlying geometry. I also caught a shadow-map
setting that was disabled and fixed a projection matrix that stayed stale after
resize. Delta time kept the animation speed consistent on both of my displays.

## Where each requirement is met

The stage and eight labs cover the required topics. The scene uses a
PerspectiveCamera with `lookAt` and an antialiased renderer with a capped pixel
ratio. Box, sphere, and plane meshes use position, rotation, and scale. Ambient
and directional lights demonstrate shading, and the four shadow settings work
together. `THREE.Clock` supplies delta time, while resize updates the aspect
ratio, projection matrix, and renderer size. The HUD reports live scene data.
