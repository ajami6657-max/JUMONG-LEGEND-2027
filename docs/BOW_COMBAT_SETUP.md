# Player bow combat prototype

The Buyeo Palace blockout adds a BOW touch button. It fires a simple arrow toward the centre of the gameplay camera view. A small centre-screen crosshair now marks the aiming point.

## Setup
- The player requires CombatantIdentity and CharacterHealth; the palace blockout adds both.
- PlayerBowCombat is added automatically and receives the generated gameplay camera.
- Test enemies need a Collider, CombatantIdentity, and CharacterHealth, with a hostile faction such as buyeo or han.
- Projectile speed, damage, cooldown, lifetime, and collision radius are configurable in the PlayerBowCombat Inspector.
- The crosshair is generated with the mobile controls canvas and does not intercept touch input.

## Prototype limits
- The arrow is a primitive visual placeholder; there is no bow model, draw/release animation, quiver, ammunition inventory, or sound.
- Aim uses the centre of the camera view; there is no dedicated touch-drag aim mode yet.
- Arrow collision uses a small sphere cast and faction checks. It is not a full physics arrow simulation.
- Companion ranged combat is not yet implemented.
- Unity compilation, scene playtesting, Android profiling, and APK packaging have not yet been performed.