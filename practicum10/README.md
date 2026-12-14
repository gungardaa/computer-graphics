# Practicum 10 | UV Mapping and PBR Texturing

**Author**  Anak Agung Putu Arda Nareswara<br>
**NRP**  5025241074<br>
**Class**  B<br>
**Group**  10

## 1. Concept

This practicum continues the table lamp project from Practicum 9. I prepared its four objects for UV mapping, unwrapped them, checked the UVs with a checker texture, and applied PBR materials. The lamp has a dark metallic base, a gold pole, a beige shade, and a glowing bulb.

## 2. Asset Preparation

Before starting the UV mapping process, the geometry and object transforms were checked.

| Object | Description |
|---|---|
| Lamp_Base | Cylindrical base with a shaped profile |
| Lamp_Pole | Thin cylindrical pole |
| Lamp_Shade | Open-bottom lampshade with Solidify modifier |
| Lamp_Bulb | Icosphere used as the light bulb |



### Geometry and Transform Preparation

1. Save a separate copy of the Practicum 9 project.
2. Check the Scale values in the Item panel.
3. Apply Scale using `Ctrl + A → Scale` to each object.
4. Inspect the geometry for unwanted or duplicate elements.
5. Recalculate normals using `Shift + N` in Edit Mode.

The Scale values were checked to ensure that each object had consistent transforms before UV mapping.

![Object preparation, scale checking, and normals recalculation](screenshots/1_object-preparation.png)

## 3. UV Mapping

### Mark Seams and Unwrap

UV seams were marked manually to control how each object was unfolded into 2D UV islands. The seam strategy was based on the shape and structure of each object.

| Object | Seam Strategy | Unwrap Method |
|---|---|---|
| Lamp Base | Vertical seam at the rear and horizontal seams around the top and bottom | Angle Based |
| Lamp Pole | Vertical seam along the side and seams around the end faces | Angle Based |
| Lamp Shade | Vertical seam at the rear and a seam around the top face | Angle Based |
| Light Bulb | Automatically separated UV islands | Smart UV Project |

For the base, pole, and lampshade, Angle Based Unwrap was used to create UV islands based on the mesh geometry. For the bulb, Smart UV Project was used because of its rounded geometry.

### UV Island Explanation

Each UV island represents a section of the 3D mesh unfolded into a 2D surface. The islands were separated according to the geometry of each lamp component.

| Object | Main UV Islands | Purpose |
|---|---|---|
| Lamp Base | Side surface and top/bottom faces | Separates the cylindrical side from its end surfaces. |
| Lamp Pole | Cylindrical side surface and end faces | Unwraps the long cylindrical surface and its caps. |
| Lamp Shade | Curved outer surface, top face, and inner surfaces | Separates the main shade surface from its additional surfaces. |
| Light Bulb | Multiple automatically generated islands | Separates the rounded surface into smaller UV sections. |

This separation helps organize the UV layout and allows textures to be applied across the different surfaces of each object.

![Marked UV seams on the lamp base](screenshots/2_seams-lampbase.png)

![Marked UV seams on the lamp pole](screenshots/3_seams-lamppole.png)

![Marked UV seams on the lamp shade](screenshots/4_seams-lampshade.png)

![Smart UV Project on the light bulb](screenshots/5_uv-lightbulb.png)


### Checker Texture Test

A checker texture helped me inspect UV stretching and distortion. I connected the nodes this way.

- Texture Coordinate – UV → Checker Texture – Vector
- Checker Texture – Color → Principled BSDF – Base Color

The checker pattern was inspected in Material Preview mode. This test helped identify whether the UV layout was stretched or distorted across the mesh surfaces.

![Checker texture applied to the lamp base](screenshots/6_checker-lampbase.png)

![Checker texture applied to the lamp pole](screenshots/7_checker-lamppole.png)

![Checker texture applied to the lamp shade](screenshots/8_checker-lampshade.png)

![Checker texture applied to the light bulb](screenshots/9_checker-lightbulb.png)

The checker test showed no significant stretching or distortion across the main surfaces of the lamp. The checker pattern was inspected to ensure that its squares remained reasonably consistent in size and shape. No major UV corrections were necessary after the initial unwrap.


### Texel Density and UV Packing

After checking the UV unwrap results, the UV islands were adjusted to achieve more consistent texel density.

I used these steps to pack the UV islands.

1. Select all UV islands in the UV Editor.
2. Use **Average Islands Scale** to normalize the relative scale of the islands.
3. Use **Pack Islands** to arrange the UV islands efficiently.
4. Check that the islands stay within the 0–1 UV space.
5. Inspect the spacing between islands to avoid unwanted overlap.

UV packing was performed separately for each object because the lamp parts use separate materials and texture sets.

![UV islands after Average Islands Scale](screenshots/10_average-islands-scale.png)


## 4. PBR Materials

### Create and Assign PBR Materials

I configured the PBR materials with the Principled BSDF shader and connected each texture map to its matching input.

| Texture Map | Color Space | Node Connection |
|---|---|---|
| Base Color | sRGB | Image Texture → Principled BSDF Base Color |
| Roughness | Non-Color | Image Texture → Color Ramp → Principled BSDF Roughness |
| Metalness | Non-Color | Image Texture → Color Ramp → Principled BSDF Metalness |
| Normal | Non-Color | Image Texture → Normal Map → Principled BSDF Normal |
| Opacity | Non-Color | Image Texture → Color Ramp → Principled BSDF Alpha |
| Displacement | Non-Color | Image Texture → Displacement → Material Output Displacement |

The Normal Map texture was connected through a Normal Map node before being connected to the Principled BSDF Normal input. Color Ramp nodes were used to adjust the values of the Roughness, Metalness, and Opacity maps. The Displacement map was connected through a Displacement node to the Material Output Displacement input.

### Texture Sources

The PBR texture maps were obtained from ambientCG, which provides downloadable materials for 3D projects.

| Object | Texture | Source |
|---|---|---|
| Lamp Base | Marble002 | https://ambientcg.com/view?id=Marble002 |
| Lamp Pole | Metal048A | https://ambientcg.com/view?id=Metal048A |
| Lamp Shade | Fabric019 | https://ambientcg.com/view?id=Fabric019 |

### Material Configuration

| Object | Material Appearance | PBR Configuration |
|---|---|---|
| Lamp Base | Dark metallic surface | Base Color, Roughness, Metalness, Normal |
| Lamp Pole | Gold/brass metallic surface | Base Color, Roughness, Metalness, Normal |
| Lamp Shade | Beige fabric-like surface | Base Color, Roughness, Normal, Opacity, Displacement |
| Lamp Bulb | Warm glowing surface | Emission |

For the lampshade, a fabric-like appearance was selected to match the original beige design. The bulb retained its warm emission color (`#FFDCA8`) with an emission strength of `5.0`.

![PBR material nodes for the lamp base](screenshots/11_pbr-lampbase.png)

![PBR material nodes for the lamp pole](screenshots/12_pbr-lamppole.png)

![PBR material nodes for the lampshade](screenshots/13_pbr-lampshade.png)


### Lighting and Final Material Check

The bulb uses an Emission material for its warm glow. I checked the following before saving.

1. Inspect the materials in Material Preview mode.
2. Switch to Rendered Viewport to inspect the final appearance.
3. Check that each texture map is connected to the correct node input.
4. Verify that the Normal Map uses a Normal Map node.
5. Check that the materials are assigned to the correct objects.
6. Save the Blender project.

![Final table lamp with PBR materials and lighting](screenshots/14_final-pbr.png)

### Environment Lighting

An HDRI environment map from Poly Haven was used to provide environment lighting for the table lamp scene.

| Information | Details |
|---|---|
| Environment | Lythwood Room |
| Source | https://polyhaven.com/a/lythwood_room |
| License | CC0 |
| Purpose | Provides soft indoor illumination and environmental reflections |

The HDRI was used to create a more natural indoor lighting environment and enhance the appearance of the lamp materials during rendering.

### Texture File Management

All downloaded PBR texture maps were organized into separate folders according to their corresponding lamp objects inside the `textures/` directory. The texture files were kept together with the Blender project to maintain their availability when the project is moved to another location. The external texture paths were checked to ensure that no missing textures occurred when reopening the project.

## 5. Problems Encountered and Solutions

During the practicum, one issue was encountered when testing the Checker Texture. Initially, the checker pattern did not respond correctly to changes in the UV layout because the UV output was not connected to the Checker Texture Vector input. This was resolved by connecting the UV output from the Texture Coordinate node to the Vector input of the Checker Texture node. After making this connection, the checker pattern displayed correctly and could be used to inspect UV stretching and distortion.

## 6. Additional PBR Model Exploration

### Model Source and Information

For the additional PBR exploration, a Gothic Statue model was downloaded from Poly Haven in Blender (`.blend`) format.

| Information | Details |
|---|---|
| Model Name | Gothic Statue |
| Source | Poly Haven |
| File Format | Blender (.blend) |
| License | CC0 |
| Texture Maps | Base Color, Roughness, Normal (OpenGL) |

**Model source**  https://polyhaven.com/a/gothic_statue

**License information**  https://polyhaven.com/license

The model is released under the CC0 license, which allows it to be used, modified, and redistributed without requiring attribution.

### PBR Texture Maps

Three texture maps were used to configure the statue's material.

| Texture Map | Color Space | Principled BSDF Connection |
|---|---|---|
| Base Color (Diffuse) | sRGB | Base Color |
| Roughness | Non-Color | Roughness |
| Normal (OpenGL) | Non-Color | Normal Map node → Normal |

The Base Color map provides the statue's surface color and visual details. The Roughness map controls how rough or smooth the surface appears. The Normal map adds surface detail by modifying the shading without changing the actual mesh geometry.


### Importing and Applying PBR Materials

I opened the downloaded Blender file and inspected the Gothic Statue and its material. The texture maps connect to the Principled BSDF as follows.

- Base Color Image Texture → Principled BSDF Base Color.
- Roughness Image Texture → Principled BSDF Roughness.
- Normal Image Texture → Normal Map node Color.
- Normal Map node Normal → Principled BSDF Normal.

The Base Color texture was set to sRGB, while Roughness and Normal textures were set to Non-Color. The Normal map was connected through a Normal Map node before reaching the Principled BSDF shader.

### Environment Lighting

An HDRI environment map from Poly Haven was used to provide environment lighting for the Gothic Statue scene.

| Information | Details |
|---|---|
| Environment | Museum of Ethnography |
| Source | https://polyhaven.com/a/museum_of_ethnography |
| License | CC0 |
| Purpose | Provides museum-style indoor illumination and environmental reflections |

The HDRI was used to create a museum-like lighting environment and enhance the statue's material appearance during rendering.

### Before and After Comparison

The model was inspected before and after applying the PBR texture maps. Before applying the PBR maps, the model was viewed using its initial material appearance. After connecting the Base Color, Roughness, and Normal maps, the material displayed more detailed surface colors, roughness variation, and normal-based surface details.

![Gothic Statue before applying PBR textures](screenshots/14_gothic-statue-before-pbr.png)

![Gothic Statue after applying PBR textures](screenshots/15_gothic-statue-after-pbr.png)

### Result

This exploration demonstrated how PBR texture maps can improve the visual appearance of an existing 3D model. By connecting Base Color, Roughness, and Normal maps to the Principled BSDF shader, the Gothic Statue gained more detailed and realistic material properties.

## 7. Challenges

Two challenges were completed during this practicum.

### Challenge 1 | Multi-material Surface

The table lamp consists of multiple components with different material properties. Separate PBR materials were assigned to the lamp base, pole, and lampshade, while the bulb used an emission material. Each material was configured according to the surface characteristics of its corresponding object.

### Challenge 2 | UV Optimization

UV optimization was performed by using Average Islands Scale and Pack Islands. These operations helped maintain more consistent relative texel density and organize the UV islands efficiently within the 0–1 UV space. The final layout was also inspected to ensure sufficient spacing and avoid accidental overlap.

## 8. Final Result

The practicum had two parts. I applied UV mapping and PBR materials to the lamp from Practicum 9, then explored PBR texturing on a second 3D model.

For the first task, the table lamp was prepared for UV mapping, unwrapped, and checked using a checker texture. The UV islands were adjusted using Average Islands Scale and Pack Islands. PBR texture maps were then connected to the Principled BSDF shader to improve the appearance of the lamp's base, pole, and lampshade. The bulb retained its warm emission material.

For the second task, a Gothic Statue model from Poly Haven was used to explore PBR texturing. Base Color, Roughness, and Normal maps were connected to the Principled BSDF shader to demonstrate how different texture maps affect the appearance of an existing 3D model.

## 9. Reflection

This practicum helped me connect 3D geometry to 2D textures through UV mapping. I marked seams, unwrapped different shapes, checked for distortion with a checker texture, and organized UV islands using Average Islands Scale and Pack Islands.

I also connected Base Color, Roughness, Metalness, and Normal maps to the Principled BSDF shader. The statue exercise gave me practice applying texture maps to an existing model and seeing how they change its surface.
