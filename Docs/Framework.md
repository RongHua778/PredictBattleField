# Predict Battle Field Framework

## Current Intention

This project starts as a turn-based 3v3 auto-battle framework.

The first goal is to keep battle simulation independent from visual presentation, so rules can be tested in EditMode before UI, animation, effects, networking, or persistence are introduced.

## Folder Layout

- `Assets/_Project/Scripts/Runtime/Core`: application bootstrap, global game state, lightweight service registration.
- `Assets/_Project/Scripts/Runtime/Battle`: battle state, phases, simulator contracts, rule extension points.
- `Assets/_Project/Scripts/Runtime/Data`: future static data adapters, importers, and config helpers.
- `Assets/_Project/Scripts/Runtime/Presentation`: scene-facing adapters for animations, camera, VFX, and board rendering.
- `Assets/_Project/Scripts/Runtime/UI`: menu, HUD, battle result, and debug UI.
- `Assets/_Project/Scripts/Editor`: Unity editor tools and inspectors.
- `Assets/_Project/Tests/EditMode`: fast tests for pure battle logic.
- `Assets/_Project/Scenes`: project scenes, separate from Unity's default sample scene.
- `Assets/_Project/Prefabs`, `Art`, `Audio`, `Settings`: production assets grouped by responsibility.

## Early Architecture Decisions

- Runtime code lives in `PredictBattleField.Runtime.asmdef`.
- Battle logic should be deterministic and mostly plain C#.
- `BattleConfig` is a ScriptableObject entry point for 3v3 lineup authoring.
- `IBattleRule` is the extension point for future systems such as targeting, initiative, damage, buffs, victory checks, and economy.
- Presentation should observe or replay battle state instead of owning combat rules.
- Initial position order is A back, A middle, A front, B front, B middle, B back.
- Defeated combatants leave the position order immediately, which changes later distance checks.
- Normal attacks do not use an attack range stat. They target the current enemy front line by default.
- When max rounds are reached, the battle finishes after that round completes. The side with more survivors wins; if tied, the side with higher total remaining HP wins; if still tied, the result is a draw.
- Each combatant has one skill slot. Active skills roll before the normal attack; chase skills are reserved for after a successful normal attack; passive skills are reserved for always-on effects.
- Implemented active skills: Cleave, 35% chance, range 3, one enemy target, deals 150% normal attack damage; Heal, 50% chance, range 3, one ally target, restores 15 HP.
- Confused combatants ignore ally/enemy targeting and choose any other alive target in range.
- `BattleConsoleRunner` can run a configured battle from the component context menu and print the full log to Unity Console.

## Next Useful Steps

1. Create a `BattleConfig` asset and use `Fill Sample 3v3 Lineup` or configure both teams manually.
2. Add `BattleConsoleRunner` to a scene object, assign the config, and run `Run Battle` from the component context menu.
3. Decide whether the first visual prototype should be 2D, 2.5D, or 3D.
