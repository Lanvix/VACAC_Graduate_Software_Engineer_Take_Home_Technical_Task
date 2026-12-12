# Modular Conveyor System

A Unity prototype for the VACAC Graduate Software Engineer take-home task. Place conveyor pieces on a floor, snap them into a continuous line, and watch products ride along them.

**GitHub:** https://github.com/Lanvix/VACAC_Graduate_Software_Engineer_Take_Home_Technical_Task

## Description

The player builds a conveyor line from the three provided pieces (long straight, short straight and incline). Pieces are dragged from a palette onto the floor, snap end to end, and carry boxes and cans along the line once the simulation is started.

### Core features

- **Drag and drop placement.** Hold a palette button, drag onto the floor and release to place. A ghost preview follows the mouse.
- **Snapping.** Each piece has Start and End snap points. The ghost snaps to the nearest free, compatible point (Start to End only) within a radius, aligning position and rotation so pieces form a continuous line. The incline snaps with the correct height change.
- **Product simulation.** Boxes and cans are spawned at the start of each line and carried along the belts, including up the incline. Belts move products by setting the velocity of physics bodies in contact with them, and products are cleaned up automatically after they leave a line.

### Extra features

- **Overlap prevention.** The ghost turns red and will not place if it would overlap an existing piece, and shows green when the position is valid.
- **Rotate and raise or lower.** Rotate in 90 degree steps. Raise or lower pieces in steps so lines can be built at different heights.
- **Delete.** Right-click a placed piece to remove it. Neighbouring snap points are freed so the line can be rebuilt.
- **Reverse direction.** Hover over a placed belt and press F to flip which way it carries products.
- **Belt speed slider.** Change belt speed live from 0x to 3x.
- **Delivered counter.** Counts products that travel along a line and reach the end.
- **Free camera.** Pan, zoom, turn, tilt and move up and down.
- **Resolution-independent UI.** The canvas scales with screen size.

## Controls

| Action | Input |
| --- | --- |
| Place a belt | Hold a palette button, drag onto the floor, release |
| Rotate piece (while dragging) | R |
| Raise or lower piece (while dragging) | X / Z |
| Reverse a placed belt | Hover over it, press F |
| Delete a placed belt | Hover over it, right-click |
| Start or stop spawning products | Start/Stop button |
| Belt speed | Slider (bottom right) |
| Move camera | WASD or arrow keys |
| Zoom | Mouse wheel |
| Turn camera | Q / E |
| Up or down | Space / Left Ctrl |
| Tilt camera | Page Up / Page Down |

## Running the build

1. Unzip `VACAC_Conveyor_Build.zip`.
2. Run the `.exe` inside the extracted folder. Keep it next to its `_Data` folder.

Windows, 64-bit.

## Development tools

- Unity 6.7 LTS (6000.7.0f1), Universal Render Pipeline
- C# in Visual Studio
- Git and GitHub Desktop, with Git LFS for the large FBX models
- Provided VACAC conveyor and product assets

## How it works

| Script | Role |
| --- | --- |
| `DragPlacer` | Palette drag and drop, ghost preview, snapping, overlap check, delete and flip |
| `SnapPoint` | Marks a Start or End connection point and whether it is in use |
| `ConveyorPiece` | Root component on each belt prefab that holds its snap points |
| `Conveyor` | Moves products touching the belt along its direction at the set speed |
| `ProductSpawner` | Spawns products at free line starts on an interval |
| `Product` | Cleans up products that fall to the floor and reports deliveries |
| `DeliveryCounter` | Shows the delivered count |
| `SpeedSlider` | Applies the speed slider value to all belts |
| `CameraController` | Free camera |
| `PaletteButton` | Starts a placement drag from the UI |

## Known limitations

- Legs on raised pieces float above the floor, since the pieces only support a single leg height.
- The delivered counter counts any product that rode a belt and then reached the floor, which includes products that fall off the side.
- Overlap detection uses bounding boxes, which is approximate for the incline.
- No undo, save or load of layouts.

## Possible future work

- Undo and redo for placement and deletion
- Save and load layouts
- Picking up and moving placed pieces
- Visible belt direction (scrolling texture or arrows)
- Delivery counting only when products leave the end of a line
