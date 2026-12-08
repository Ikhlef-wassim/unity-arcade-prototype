# Unity Arcade Prototype

Unity C# gameplay scripts. It holds scripts that you can drop into a Unity project, not a full project you open on its own.

## What's here

### `PlayerDashController`
A 2D platformer controller with movement, jumping and a dash.

- **Move:** `A` / `D` or arrow keys
- **Jump:** `Space`, only when standing on a floor (walls and mid-air don't count)
- **Dash:** `Left Shift`, a short burst in the direction you last moved, with a cooldown. Gravity is paused during the dash so it stays level.
- Speed, jump force, dash speed, dash length, cooldown and ground layers can all be tuned in the Inspector.

File: [`Assets/Scripts/PlayerDashController.cs`](Assets/Scripts/PlayerDashController.cs)

## Using it in your project
1. Copy `PlayerDashController.cs` into your project's `Assets/Scripts/` folder.
2. Add it to your player object. A `Rigidbody2D` is added automatically; also give the player a `Collider2D`.
3. Give your floors colliders, and set **Ground Layers** if you only want some layers to count as ground.

Needs Unity 6 or newer (uses `Rigidbody2D.linearVelocity`) and the old Input Manager, or **Active Input Handling** set to **Both**.

## Tech
- Unity
- C#
- Git LFS set up for binary assets
