# Herdsman Prototype

A small 2D Unity game, built as a public code sample: the code is what's being shown, so clarity and
structure matter more than features. Gameplay: the player taps the field to move a herdsman, who
gathers cattle and brings them to a pen for points before time runs out.

## How we work

- **Juan leads.** He makes the architecture decisions and defines the steps. Implement the current step
  only. When a step needs a decision that isn't recorded in [Decisions](#decisions), propose options with
  trade-offs and wait; don't pick one and build on it.
- **One step at a time.** Finish a step, verify it (compiles, tests pass), report, then stop.
- **Record decisions.** When Juan decides something, add it to [Decisions](#decisions) in the same change.
- **Commits.** Author every commit as `Juan David Galindo <115429957+JuandavidBlackwing@users.noreply.github.com>`.
  Never add `Co-Authored-By`, session links or any AI attribution to commits, PRs, code or comments.
  Use short imperative messages that describe the change.

## Project facts

- Unity **6000.3.17f1**, URP with the **2D Renderer** (`Assets/Settings/Renderer2D.asset`).
- Packages already installed: Input System, 2D Sprite, Tilemap (+ extras), 2D Animation, Aseprite
  importer, Test Framework, uGUI.
- Input: the Input System (`Assets/InputSystem_Actions.inputactions`). Don't use the legacy `Input` class.
- Target: desktop and mobile. Pointer input must work for both mouse clicks and touch.
- Art: pixel art, see [docs/art-style.md](docs/art-style.md) before making or importing any visual.

## Game rules

The source of truth for gameplay. Each rule has an id so code, tests and commits can refer to it.
Tunable values are in capitals and must come from one config asset, never hard-coded.

| Value | Meaning | Default |
|---|---|---|
| `N` | Max animals following the hero at once | 5 |
| `S` | Points per delivered animal | 1 |
| `T` | Level duration, in seconds | 30 |
| `R` | Distance at which an idle animal notices the hero | to tune |
| `HeroSpeed`, `FollowerSpeed` | Movement speeds | to tune |

- **R1 Field.** The level has a bounded field where animals spawn and a fixed pen area.
- **R2 Spawn.** Animals appear at random positions inside the field (never inside the pen) and stay idle,
  waiting for the hero.
- **R3 Move.** A click or tap on the field sets the hero's destination and he walks to it. A new click
  while he is moving replaces the destination immediately.
- **R4 Recruit.** When the hero comes within `R` of an idle animal and fewer than `N` animals follow him,
  that animal starts following him.
- **R5 Full group.** With `N` followers, idle animals ignore the hero, even within `R`.
- **R6 Deliver.** When the hero enters the pen, every follower is removed and the score increases by
  `S` per animal. The group is empty again, so recruiting resumes.
- **R7 Time.** A countdown of `T` seconds starts with the level. At zero, play stops and a window shows
  the score with a Restart button. Followers not delivered score nothing.
- **R8 Restart.** Restart resets score, timer, hero position and animals, as a fresh level.

## Decisions

Recorded architecture and design decisions. Empty until Juan makes them.

| # | Decision | Date |
|---|---|---|

### Open questions

Not decided yet. Don't build on any of these without asking.

- Architecture: how gameplay systems are coordinated, and how UI learns about state changes.
- Folder layout, assembly definitions and test strategy (Edit Mode, Play Mode, plain C#).
- Spawning: how many animals, all at once or over time, minimum spacing between them.
- Idle behaviour: animals stand still or wander a little.
- Following: how followers arrange themselves behind the hero (trail, loose cluster) without stacking.
- Clicks outside the field or on the pen: ignore, or clamp to the nearest walkable point.
- Same-frame tie: if the hero reaches the pen as time runs out, does the delivery count.
