# Reachable challenge layouts

Coordinates below are world-space piece **parent** positions. Spawn at (5, 9, 5). Rotate at spawn height, move in half-unit steps, then descend with A. A positive X quarter turn is Z on the keyboard.

| ID | Piece | Rotation around X | Final position |
| --- | --- | --- | --- |
| 101 Original tower | first A1 | 0° | (3.5, 1.5, 3.5) |
| 101 Original tower | second A1 | 180° | (3.5, 1.5, 3.5) |
| 102 Warm-up I | I | 0° | (3.5, 1, 3) |
| 103 Flat square | O | 90° | (3.5, 1, 3.5) |

The two A1 pieces fill complementary halves of a 2×2×2 cube. The second piece descends through the open column. The I occupies x = 2…5 at z = 3. The square occupies x and z = 3…4.

Run `python3 Tests/layouts.py` with NumPy from the repository root. It reads the Unity YAML cell references, composes parent transforms, and checks the rays along +Y, +Z and +X against enabled 0.95-unit trigger boxes. The floor centre is y = 0. The bottom block centre is y = 1. This verifies the specific placements geometrically. Test the control path and collision response separately in Unity.
