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
- **Branches.** Juan merges through pull requests. Start each piece of work on a new branch from the latest
  `main`, and never push to a branch whose pull request is already merged: check with `git fetch` first.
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

## Layout

| Path | What | Rules |
|---|---|---|
| `Assets/Herdsman/Core` | `Herdsman.Core` assembly: all game state and rules | Plain C#. `noEngineReferences`: no `UnityEngine` |
| `Assets/Herdsman/Tests/Core` | `Herdsman.Core.Tests`: NUnit tests of Core | Plain NUnit only, so they run in Unity and in .NET |
| `DotNet/` | .NET test project that compiles Core and its tests outside Unity | C# 9, like Unity 6 |

## Running the tests

From the repository root, without Unity (needs the .NET 8 SDK):

```bash
./run-tests.sh
```

Extra arguments go to `dotnet test`, e.g. `./run-tests.sh --filter GameConfigTests`. The same tests run in
Unity's Test Runner (Edit Mode), or from Unity's command line:

```bash
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml
```

Every change to Core comes with tests, and `./run-tests.sh` must pass before a commit. The one exception is a
tests-first step Juan asked for: its tests may fail against stubs, and the commit message says so.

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

Recorded architecture and design decisions, made by Juan.

| # | Decision | Date |
|---|---|---|
| D1 | The whole game runs on plain C# state and logic. MonoBehaviours are thin views or adapters: they read state, forward input and draw, with no rules of their own. | 2026-12-07 |
| D2 | No singletons, no static mutable state, no service locators. | 2026-12-07 |
| D3 | Dependency injection through **our own small container**, modelled on VContainer but much smaller. No third-party DI package. Dependencies are visible in code: constructor injection for plain C# classes, an explicit inject method only on MonoBehaviours, which can't have constructors. Core classes never reference the container. | 2026-12-07 |
| D4 | One composition root, a `LifetimeScope`-style installer, wires the game. Nothing else creates services. | 2026-12-07 |
| D5 | Tests run from the command line. Core and its tests are plain C#, so they also run with `dotnet test`, no Unity needed. | 2026-12-07 |
| D6 | Core uses `System.Numerics.Vector2` for positions: it works in Unity and in .NET. Views convert to Unity types. | 2026-12-07 |
| D7 | A plain `Level` class owns the game state and advances it with `Tick(deltaTime)`, running the gameplay steps in a fixed order. Input reaches it as commands (`MoveHeroTo`). | 2026-12-07 |

### Open questions

Not decided yet. Don't build on any of these without asking.

- How views learn about state changes (read state each frame, or one-way notifications from `Level`).
- How the DI container is shaped: registration API, lifetimes, scopes.
- Spawning: how many animals, all at once or over time, minimum spacing between them.
- Idle behaviour: animals stand still or wander a little.
- Following: how followers arrange themselves behind the hero (trail, loose cluster) without stacking.
- Clicks outside the field or on the pen: ignore, or clamp to the nearest walkable point.
- Same-frame tie: if the hero reaches the pen as time runs out, does the delivery count.
