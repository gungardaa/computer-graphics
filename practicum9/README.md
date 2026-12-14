# Practicum 9 | Blender Fundamental 3D Modeling

**Author**  Anak Agung Putu Arda Nareswara<br>
**NRP**  5025241074<br>
**Class**  B<br>
**Group**  10

## 1. Concept
The project is a modern table lamp built from basic primitives. It has a dark metallic base, a gold stem, a matte shade, and a glowing bulb.

## 2. Initial Primitives
The lamp uses four separate primitive objects.
| Object | Primitive | Purpose |
| --- | --- | --- |
| Lamp base | Cylinder | Lamp base |
| Lamp pole | Cylinder | Lamp pole |
| Lampshade | Cylinder | Lampshade |
| Light bulb | Icosphere | Light bulb |

Each part was created as a separate object so it could be edited and assigned a material independently. 

## 3. Modeling Operations and Modifiers
| Tool / Modifier | Where it was used | Purpose |
| --- | --- | --- |
| Loop Cut (Ctrl + R) | Lamp base | Adds edge loops to control the shape of the base. |
| Scale (S) | Base, lampshade, and pole | Adjusts the size and shape of each part. |
| Extrude (E) | Lamp pole | Extends the pole upward. |
| Inset (I) | Optional detail on the top face of the lamp base | Creates a smaller face and a border for a recessed detail. The supplied guide does not show this operation. |
| Delete Face (X) | Bottom of the lampshade | Opens the bottom of the shade. |
| Bevel (Ctrl + B) | Edges of the lamp base | Softens sharp edges. |
| Bevel Modifier | Lamp base | Adds smoother edges with adjustable settings. |
| Solidify Modifier | Lampshade | Adds thickness to the shade. |
| Shade Auto Smooth | All objects | Makes the surfaces look smoother. |


## 4. Modeling Process
### Step 1 – Create the Lamp Base
1. Start with a cylinder primitive.
2. Enter Edit Mode (Tab).
3. Use Loop Cut (Ctrl + R) to add supporting edge loops.
4. Scale (S) the upper and lower sections to form the base.

![A cylinder primitive with horizontal loop cuts added in Edit Mode](screenshots/1_primitive_loop-cut.png)
![The cylinder shaped into an hourglass form by scaling the top and bottom faces](screenshots/2_scale-lampbase.png)

### Step 2 – Create the Lampshade
1. Return to Object Mode (Tab).
2. Add a new cylinder for the lampshade.
3. Enter Edit Mode and scale the upper and lower sections to shape the shade.
4. Select the bottom face and delete it to make the shade open.

![A new cylinder primitive added above the lamp base in Object Mode](screenshots/3_lampshade-cylinder.png)
![The lampshade cylinder scaled to form a cone shape](screenshots/4_scale-lampshade.png)
![The bottom face of the lampshade deleted to make it hollow](screenshots/5_remove-bottom-face.png)

### Step 3 – Create the Pole and Bulb
1. Return to Object Mode before adding another primitive.
2. Add a new cylinder for the lamp pole.
3. Scale the cylinder down to make it thinner.
4. Enter Edit Mode and use Extrude (E) to extend the pole upward.
5. Add an Icosphere for the bulb.

![A small, thin cylinder added and scaled down for the lamp pole](screenshots/6_add_scale-lamppole.png)
![The pole extended upward using Extrude, with an Icosphere added for the bulb](screenshots/7_extrude-lamppole_add-bulb.png)


### Step 4 – Bevel the Lamp Base
1. Select the lamp base.
2. Enter Edit Mode and select the edges that need to be softened.
3. Use Bevel (Ctrl + B) to round the selected edges.

![Manual bevel applied to the middle edge loop of the lamp base](screenshots/8_bevel-lampbase.png)


### Step 5 – Add Modifiers
**Bevel modifier on the lamp base**
- Amount of 0.05 m
- 10 segments

**Solidify modifier on the lampshade**
- Thickness of 0.05 m

The Bevel Modifier softens the base edges. The Solidify Modifier gives the lampshade visible thickness.

![Bevel Modifier settings applied to the lamp base with an amount of 0.05m and 10 segments](screenshots/9_bevel-mod-lampbase.png)
![Solidify Modifier settings applied to the lampshade with a thickness of 0.05m](screenshots/10_solidify-lampshade.png)


### Step 6 – Smooth the Objects
Use Shade Auto Smooth on all objects to soften their appearance.
![Shade Auto Smooth applied to all objects to soften the surfaces](screenshots/11_smooth-object.png)



### Step 7 – Assign Materials
Create and assign a separate material to each object.
| Object | Base Color | Metallic | Roughness | Additional setting |
| --- | --- | --- | --- | --- |
| Lamp base (Cylinder) | Dark Grey #2B2B2B | 0.8 | 0.3 | None |
| Lamp pole (Cylinder.001) | Gold #D4AF37 | 1.0 | 0.2 | None |
| Lampshade (Cylinder.002) | Beige #F5F5DC | 0.0 | 0.7 | None |
| Bulb (Icosphere) | White | N/A | N/A | Emission color #FFDCA8, strength 5.0 |

The base and pole use metallic materials. The lampshade uses a matte material, while the bulb uses warm emission to create a glowing appearance. 

![Materials assigned to each object showing the dark grey base, gold pole, and beige shade](screenshots/12_assign-materials.png)


### Step 8 – Final Check
1. Inspect the lamp from the front, side, and perspective views.
2. Check that the base, pole, shade, and bulb are separate objects.
3. Check the Bevel and Solidify Modifier settings.
4. Check that the materials are assigned to the correct objects.
5. Save the Blender project.

![The final rendered table lamp showing the glowing bulb and complete materials](screenshots/13_final.png)


## 5. Problems Encountered and Solutions
I sometimes added a primitive while still in Edit Mode, which merged it into the selected mesh. Switching back to Object Mode before adding a primitive kept the base, pole, shade, and bulb as separate objects.

## 6. Final Result
The finished lamp has a dark grey base, a gold pole, an open beige shade, and a warm glowing bulb. Loop Cut and Scale shaped the base and shade. Extrude extended the pole, while Bevel and Solidify refined the edges and added thickness.

## 7. Reflection
This practicum gave me practice building an asset from primitives and editing its parts separately. I used Loop Cut, Scale, Extrude, and Bevel to shape the mesh, then adjusted the Bevel and Solidify modifiers. Assigning a material to each part let me give the base, pole, shade, and bulb distinct finishes.
