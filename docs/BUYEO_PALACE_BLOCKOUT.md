# Buyeo Palace First Environment Blockout

## Purpose
Create the first runtime 3D greybox for the game using Unity built-in primitives. This is a functional layout prototype, not final character art, final architecture, or a verified historical reconstruction.

## Script
- `Assets/Scripts/World/BuyeoPalaceBlockout.cs`
- `Assets/Scripts/Player/ThirdPersonMotor.cs`
- `Assets/Scripts/Player/MobileJoystick.cs`

## Setup
1. Open or create a Unity 3D test scene.
2. Create an empty GameObject named `BuyeoPalaceBuilder`.
3. Attach `BuyeoPalaceBlockout`.
4. Press Play. The script generates a courtyard, perimeter walls and gate, main hall, throne placeholder, training platform, target posts, market stalls, lighting, a capsule hero, a follow camera, and an on-screen touch joystick.
5. The joystick drives the existing third-person motor. The legacy keyboard axes remain available when no external touch input is active.

## Blockout areas
- Main palace hall and royal dais at the north side.
- Open central stone path and courtyard.
- Training yard with simple archery target placeholders.
- Three market stall placeholders.
- Perimeter walls and a south gate opening.

## Important
- The environment is generated at runtime and is not a saved Unity Scene asset.
- Built-in primitives and simple materials are placeholders. Replace them with original or properly licensed models, textures, animation, and audio.
- The prototype currently has movement only; no finished combat, dialogue, horse riding, or quest progression is wired into this scene.
- The script has not been compiled in Unity or run on a physical Android device. Do not treat this as a completed APK.
- Profile performance on the actual Exynos 1280 / Mali target before adding high-detail assets.
