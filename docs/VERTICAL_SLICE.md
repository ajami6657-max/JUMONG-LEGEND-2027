# First playable vertical slice

## Goal
Deliver one small offline mission loop before expanding into a large open world.

## Included systems
- Third-person player movement and follow camera.
- One training-ground environment and one enemy archetype.
- Sword attack and bow projectile.
- Enemy health, chase, and basic melee response.
- One Persian-language quest with a clear completion condition.
- Android touch controls wired to the public methods on gameplay scripts.

## Scene assembly checklist
1. Create a Unity scene named `TrainingGround`.
2. Add a plane, a few primitive obstacles, directional light, and a baked or simple ambient setup.
3. Add a player capsule with CharacterController, ThirdPersonMotor, and SwordCombat.
4. Add a camera with ThirdPersonCameraFollow and assign the player target.
5. Add an enemy capsule with NavMeshAgent, EnemyHealth, and EnemyChaseAI.
6. Bake a NavMesh using the navigation workflow available in the selected Unity version.
7. Create an ArrowProjectile prefab and assign it to BowController.
8. Add Canvas touch buttons that call `SwordCombat.Attack` and `BowController.Fire`.
9. Create a QuestDefinition asset and connect quest progress to mission events.

## Acceptance checks
- Player can move, rotate, and remain grounded.
- Camera follows without entering the player model.
- Sword hit damages an enemy only once per attack window (add hit de-duplication before production).
- Arrow moves forward and damages a valid target.
- Enemy follows only inside detection range and stops to attack nearby.
- Quest progress reaches completion and raises its event.
- APK launches offline and is profiled on an Exynos/Mali device.

This checklist describes work to assemble in Unity; it is not evidence that a playable scene or APK already exists.
