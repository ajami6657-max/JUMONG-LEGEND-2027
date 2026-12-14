# Player melee combat prototype

The Buyeo Palace blockout now creates the player combat components and four touch controls.

## Touch controls
- ATTACK: quick melee strike.
- HEAVY: slower, stronger melee strike.
- GUARD: toggle guard; incoming damage is reduced by 65% while active.
- DODGE: short forward evasive movement with a one-second cooldown.

## Enemy setup
A target must have a Collider, CombatantIdentity, and CharacterHealth. Set its faction to a hostile faction such as buyeo or han. The player blockout uses damul_goguryeo. Companions also use their catalogue faction.

## Prototype limits
- Attacks use a short overlap-sphere check, not animated weapon hitboxes.
- Dodge currently moves forward only; directional dodge, stamina, hit reactions, combo animation, blocking animation, and weapon equipment are not implemented.
- Guard is a toggle, so tap again to stop guarding.
- This is greybox gameplay using original placeholder forms. It is not final character art.
- Unity compile, runtime testing, Android profiling, and APK packaging remain outstanding.
