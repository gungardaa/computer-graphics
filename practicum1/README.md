# Practicum 1 | Graphics Playground

**Author**  Anak Agung Putu Arda Nareswara<br>
**NRP**  5025241074<br>
**Class**  B

Website  https://ardanareswara-computer-graphics.vercel.app

This first Computer Graphics practicum uses the Canvas 2D API. The page draws shapes from stored coordinates and colours, then updates them in response to mouse and keyboard input. It includes the required primitives, a triangle made from three vertices, moving objects, live coordinates, five challenges, and a few extra demos.

Open `index.html` in a browser to run it. No build step or server is needed.

## How drawing works

Each shape is stored as data, then drawn from that data on every frame.

```
data → coordinate → primitive → draw → frame → pixels
```

Input changes the data. The next frame shows the update.

```
user input → update data → draw frame → display → repeat
```

Each canvas has a `draw()` loop scheduled with `requestAnimationFrame()`. The browser calls it before repainting. Pointer movement, clicks, and held keys update the same state that the loop reads, so the next frame reflects the input.

## How the code is organised

`main.js` has one self-contained block for each canvas. Each block uses an IIFE to keep its variables local. Shared helpers handle common drawing and readout tasks.

- `point()` turns a pointer event into canvas coordinates and scales for CSS, so drawing lines up with the cursor even on responsive or high-DPI screens.
- `grid()` draws the faint grid, the x and y axes, and a pixel ruler on every canvas, which makes the coordinate system visible instead of implied.
- `hud()` renders the small monospace readout in the corner (frame number, position, velocity, held keys).
- `row()` produces one key/value line for the live data panels.

One palette array is shared by the demos.

```js
var PALETTE = ["#4DF3FF", "#6BE4D2", "#76A8FF", "#70B2E6", "#D9E6F2"];
```

## The main playground

The main canvas is 800 × 500 pixels. It starts with four shapes, one for each primitive.

```js
{ type: "rect",     x: 120, y: 90,  w: 64, h: 64, color: "#70B2E6", stroke: 2 }
{ type: "line",     x1: 320, y1: 80, x2: 430, y2: 250, color: "#76A8FF", stroke: 3 }
{ type: "circle",   x: 620, y: 130, r: 30, color: "#D9E6F2", stroke: 2 }
{ type: "triangle", ax: 170, ay: 350, bx: 170, by: 440, cx: 300, cy: 440, color: "#6BE4D2", stroke: 2 }
```

A rectangle is a position plus a width and height. A line is two points. A circle is a center and a radius. A triangle is three vertices, A, B and C.

`paint()` selects a drawing path from each shape's `type`. Canvas has no triangle primitive, so the code connects three vertices and closes the path.

```js
ctx.moveTo(s.ax, s.ay);
ctx.lineTo(s.bx, s.by);
ctx.lineTo(s.cx, s.cy);
ctx.closePath();
```

### Drawing shapes by dragging

Pressing on the canvas records the start point. As you drag, a dashed preview follows the cursor. On release, `make()` turns the drag into a shape for the active tool.

```js
if (tool === "rect") return { type: "rect", x: Math.min(a.x, b.x), y: Math.min(a.y, b.y), w: Math.abs(a.x - b.x), h: Math.abs(a.y - b.y), color: color, stroke: stroke };
```

A drag supplies two points for a triangle. The start point becomes vertex A, a vertical leg defines B, and the end point becomes C.

The toolbar updates `tool`, `color`, and `stroke`. Undo removes the last entry from `shapes`. Clear empties the array. The draw loop renders the current array each frame.

## Moving objects

The motion canvas, also 800 × 500, combines three interactions on one screen.

The square follows the mouse. On every pointer move its position is set to the cursor, then clamped so it never leaves the canvas.

```js
square.x = Math.max(0, Math.min(W - square.s, p.x - square.s / 2));
```

The `Math.max` and `Math.min` calls keep the square inside the canvas.

The circle uses held-key state for continuous movement. `keydown` and `keyup` update a map of the keys that are down.

```js
window.addEventListener("keydown", function (e) { keys[e.key.toLowerCase()] = true; });
window.addEventListener("keyup", function (e) { keys[e.key.toLowerCase()] = false; });
window.addEventListener("blur", function () { keys = {}; });
```

`draw()` reads that map each frame and moves the circle while a key stays down.

```js
if (keys.w || keys.arrowup) circle.y -= speed;
if (keys.s || keys.arrowdown) circle.y += speed;
```

The `blur` listener clears the state when the window loses focus, so a key stuck down cannot leave the circle drifting on its own.

Clicking the square cycles its colour. The event handler checks whether the pointer landed inside it, then advances the palette index.

```js
if (p.x >= square.x && p.x <= square.x + square.s && p.y >= square.y && p.y <= square.y + square.s) {
  ci = (ci + 1) % PALETTE.length;
}
```

Clicks trigger one colour change. Held keys keep moving the circle until they are released.

## Challenge A | Bouncing object

The bouncing dot uses a position, a velocity, and boundary checks.

```js
x += vx; y += vy;                     // position += velocity
if (x - r < 0 || x + r > W) vx = -vx; // wall hit? velocity flips
if (y - r < 0 || y + r > H) vy = -vy;
```

Each frame the dot moves by its velocity. When an edge is crossed, the matching velocity component is negated, so the dot heads back the other way. Clicking anywhere teleports the dot by overwriting its position, which shows that position is just a number in memory.

## Challenge B | Follow the mouse

A circle follows the cursor because each pointer move updates its position.

```js
cx = Math.max(r, Math.min(W - r, p.x));
cy = Math.max(r, Math.min(H - r, p.y));
```

The clamp keeps the circle's center at least one radius away from the edges. The demo also draws dashed guides from the circle down to the x axis and across to the y axis, so you can read the exact coordinate pair the circle is sitting on.

## Challenge C | Change colour on click

The colour list and current index track its colour. Each click advances the index and wraps back to zero at the end.

```js
canvas.addEventListener("click", function () { i = (i + 1) % PALETTE.length; });
```

The frame loop then simply draws with `PALETTE[i]`. The event only edits the data. Drawing code is unchanged.

## Challenge D | Move with the keyboard

This standalone demo uses the same state-based technique as the motion canvas. Each frame, the square moves by `speed` for every directional key currently held.

```js
if (keys.w || keys.arrowup) y -= speed;  // read held keys each frame
if (keys.s || keys.arrowdown) y += speed;
if (keys.a || keys.arrowleft) x -= speed;
if (keys.d || keys.arrowright) x += speed;
```

Because both W/A/S/D and the arrow keys feed the same state map, you can hold W and the right arrow together and the square moves diagonally. That multi-key behaviour is a direct result of reading a state map instead of responding to individual key press events.

## Challenge E | Show mouse coordinates

`pointermove` stores the cursor position. The draw loop displays the coordinates in the middle of the canvas.

```js
canvas.addEventListener("pointermove", function (e) {
  var p = point(canvas, e, W, H);
  mx = p.x; my = p.y;
});
```

Because `point()` accounts for CSS scaling, the reported numbers are the actual canvas coordinates, with no mismatch on high-DPI or responsive screens.

## The optional experiments

Three optional demos use the same drawing loop.

### Click to create circles

Every click pushes a new circle object into an array. The draw loop paints each entry.

```js
circles.push({ x: p.x, y: p.y, r: 20, color: PALETTE[circles.length % PALETTE.length] });
```

Multiple objects on screen is just multiple entries in one array.

### Trail mode

The animation loop clears the canvas each frame. Trail mode stores the last 60 positions in an array and draws them with increasing opacity. Older dots are more transparent, while newer ones are closer to full opacity.

```js
trailPoints.push({ x: x, y: y });
if (trailPoints.length > maxTrail) trailPoints.shift();
```

Each stored point is drawn with an alpha that scales from nearly invisible to half opaque.

```js
var alpha = (i + 1) / trailPoints.length * 0.5;
ctx.fillStyle = "rgba(107, 228, 210, " + alpha + ")";
```

Older points use lower alpha values. The spacebar toggles the trail and clears its stored positions.

### Multiple moving objects

The demo uses four objects. Each has its own position, radius, colour, and velocity.

```js
{ x: 50,  y: 60,  vx: 2,    vy: 0,    r: 12, color: "#4DF3FF" },
{ x: 120, y: 150, vx: 0,    vy: 1.5,  r: 16, color: "#6BE4D2" }
```

The loop updates and draws all four objects. Their individual position and velocity values determine how each one moves.

## Where each requirement is met

| Requirement | Where it is implemented |
|---|---|
| Canvas of at least 800 × 500 | `drawCanvas` and `motionCanvas` are both 800 × 500 |
| At least 3 primitive types | Four types, `rect`, `line`, `circle`, and `triangle` |
| At least 4 colours visible | `PALETTE` holds 5 colours, used across every canvas |
| A triangle from three vertex coordinates | The seeded triangle and drag-created triangles, whose data is `ax, ay, bx, by, cx, cy` |
| At least one moving object | The bouncing dot, the keyboard-driven circle, and the four moving circles |
| Keyboard translation using state-based input | A `keys` map written by `keydown`/`keyup` and read every frame in `draw()` |
| Mouse coordinate display | Challenge E, plus the live data panels and corner HUDs on every demo |
| Source split into `index.html` and `app.js` | The site uses `index.html` and `app.js`. The practicum page has its own `index.html` and `main.js` |
| Comments on important parts | Every block and every non-obvious line has a short comment |
| Runs directly in the browser | Static files, no build step |

The page also demonstrates the required mouse-follow, click-to-change-colour, and keyboard movement interactions.

## The mechanics, in short

The main ideas are summarized below.

- **Where does an object's position live?** In plain data such as `square.x` and `square.y`. The drawing code only reads the data to draw the object.
- **What is the canvas coordinate system?** The origin `(0, 0)` is the top-left corner. x grows to the right and y grows downward. The grid, axes, and ruler on every canvas make this visible.
- **How is the triangle formed?** From three vertices connected with `lineTo`, closed with `closePath()`.
- **How is a frame updated?** `requestAnimationFrame(draw)` schedules the next repaint roughly 60 times a second.
- **How does input change data?** Input handlers write to variables, and the draw loop reads them on the next frame.
- **How does data become an image?** Each primitive is drawn with its current coordinates and colour, and the pixels last only until the next `clearRect`.

## Running it

Open `index.html` directly in any modern browser. To use a local server, run these commands from this folder.

```
python -m http.server 8000
```

and open `http://localhost:8000/`.
