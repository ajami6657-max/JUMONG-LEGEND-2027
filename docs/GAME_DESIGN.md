# Game Design Brief

## Working title
JUMONG LEGEND 2027

## Genre and platform
Third-person 3D action-adventure with light RPG progression. Android first; offline single-player.

## Creative direction
A cinematic adventure in the ancient Korean-inspired world associated with the Jumong television story. The long-term goal is to support recognizable series characters and actor likenesses only if the required rights are secured. Until then, use clearly original placeholder characters and art.

## Core gameplay loop
1. Explore a compact story location.
2. Speak with characters and accept a mission.
3. Track clues or travel to the objective.
4. Use archery, sword combat, stealth, or mounted travel.
5. Complete the objective and receive story progression or equipment rewards.

## Initial playable vertical slice
- One small forest-and-training-ground map.
- One original placeholder hero.
- Third-person movement and camera.
- Bow aiming and projectile prototype.
- One target practice objective.
- Persian UI labels and subtitles.
- Local save/load for mission completion.

## Planned systems
- Character controller and camera
- Bow and sword combat
- Enemy perception and basic AI
- Dialogue and branching choices
- Quest and objective tracking
- Inventory and equipment
- Horse riding
- Story campaign and cinematic scenes
- Offline save system
- Persian localization

## Mobile constraints
- Scalable quality settings.
- Conservative texture sizes and draw calls.
- Object pooling for projectiles and effects.
- Profile on Exynos/Mali hardware; do not infer compatibility from Snapdragon testing.
- Provide a fallback graphics path if Vulkan is unavailable or unstable.

## First milestone acceptance criteria
- Unity project opens without compile errors.
- Android build can be generated from Unity.
- Player can move around the test map.
- Camera follows without clipping through the ground.
- Bow can be aimed and fired at a target.
- Mission completion is saved locally.

## Scope safeguards
A complete open-world game is a large production. Build and validate a small playable vertical slice before expanding the map, cast, and campaign. An APK should only be called ready after a successful build and installation test.
