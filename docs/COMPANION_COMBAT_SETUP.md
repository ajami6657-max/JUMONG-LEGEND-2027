# Companion melee combat prototype

This is a greybox combat loop, not a finished combat system.

## Configure companions
1. Keep the existing CharacterRosterDatabase and CompanionSquadSpawner setup.
2. The spawner adds CombatantIdentity, CharacterHealth, and CompanionCombatAI to each spawned companion.
3. Companion faction is copied from the catalogue entry (currently damul_goguryeo).

## Configure a test enemy
1. Create a Capsule or character prefab with a Collider.
2. Add CombatantIdentity and CharacterHealth.
3. Set its faction to a hostile value such as buyeo or han in the Inspector.
4. Place it within roughly 11 metres of the squad. Companions scan periodically and attack hostile targets in melee range.
5. For a test target, enable destroyOnDeath on CharacterHealth if you want the enemy GameObject removed at zero health.

## Prototype limits
- Damage is applied by a timed proximity hit; there are no weapon hitboxes, blocking, stamina, hit reactions, death animation, ranged attacks, or combat navigation yet.
- Companions pause formation following while they have a target. They do not pathfind around obstacles.
- Physics.OverlapSphere requires the enemy to have an enabled Collider.
- This is original placeholder gameplay code. Series likenesses and protected assets still require appropriate licences.
- Unity compilation, scene playtesting, Android profiling, and APK packaging have not yet been performed.
