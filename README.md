# Pancake Stack Game

A 3D pancake-catching and stacking prototype built with Unity. Developed at the end of a six-week game development training program to bring together core gameplay mechanics and structured data-based stacking logic.

## Gameplay & Controls
- **Movement:** `W, A, S, D` or `Arrow Keys` (camera-relative movement).
- **Goal:** Catch falling pancakes with the pan and stack them as high as possible.

## How to Play (Download & Run)
No Unity installation is required:
1. Go to the **Releases** section on the right sidebar (or open the `v1.0` release).
2. Download `PancakeGame.zip` under **Assets**.
3. Extract the archive to a folder and run **`Activity.exe`**.

## Technical Details
- **Game Engine:** Unity `2022.3.11f1`
- **Language:** C#
- **Core Scripts:**
  - `BasketMovement.cs`: Smooth camera-relative movement (`Rigidbody.velocity`) and `List<Transform>`-based stack management.
  - `Linking.cs`: Height and distance checking (`Renderer.bounds`) to catch falling pancakes and attach them to the stack.

## Notes
As an initial Unity prototype, it may contain minor physics or visual quirks. The project is designed to demonstrate a playable core loop and a list-based stacking architecture.
