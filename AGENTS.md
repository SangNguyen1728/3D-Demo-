# 3ddemo-bida — Agent Instructions

Unity 6 (6000.0.47f1) 3D billiards/pool game with PvP, character skills, and multiple game modes (8-ball, 9-ball).

## Build & Run
- **Open in Unity Hub** → select `3ddemo-bida` folder (Unity 6000.0.47f1 required)
- **Scenes**: `Assets/Scenes/HomeScene.unity` (main menu), `Assets/Scenes/PlayScene.unity` (gameplay), `Assets/Scenes/LoadingScene.unity`
- **Build Target**: StandaloneWindows64 (verified: StandaloneOSX also builds)
- **Test Framework**: `com.unity.test-framework` (NUnit) — run via Unity Editor → Window → General → Test Runner. No test files exist yet; add under `Assets/Tests/`.
- **Assembly Definitions**: `Assets/Script/Core/Core.asmdef` — contains `StaminaManager`, `StaminaManagerRegistry` (no gameplay dependencies). Most gameplay scripts remain in `Assembly-CSharp` due to heavy interdependencies; add more `.asmdef` files as dependencies are reduced.

## Key Architecture
- **Entry Points**: `GameManager` (UI flow), `CueStickController` (shot logic), `PocketTowPs` (game rules)
- **Registries** (static dictionaries keyed by playerNumber): `PlayerManagerRegistry`, `StaminaManagerRegistry`, `BuffManagerRegistry`
- **Service locator**: `GameServices` (`Assets/Script/GameServices.cs`) — cached refs to `PocketTowPs`, `CueStickController`, `GameManager`, `Aiming`, `BallInventoryManager`, `CueBallController`, `FixedShieldSkill`, `AnyGlaszekManager`. Use instead of `FindFirstObjectByType`.
- **Registries with auto-registration**: `BallRegistry` (`BallNo`), `HoleLogicRegistry` (`HoleLogic`), `BallHealthRegistry` (`BallHealth`), `BeelzitaBallBehaviorRegistry` (`BeelzitaBallBehavior`), `PlayerSkillControllerRegistry` (`PlayerSkillController`). Components self-register in `Awake`/`OnEnable`/`OnDisable`/`OnDestroy`.
- **Split god classes** (prefer these over the old monoliths):
  - `PocketTowPs` → delegates to `TurnManager`, `BallPocketHandler`, `GameRules` (`EightBallRules`, `NineBallGameRules`)
  - `CueStickController` → delegates to `CueShotController` (shot state machine, `HitCueBall`)
  - `SkillSelectionManager` → delegates to `SkillSelectionState` (state machine + queue)
  - `SkillSelectionUI` → delegates to `SkillSlotRenderer`, `SkillUseButtonRenderer`, `SkillShotControlFader`, `SkillBadgeUI`
- **URP**: Universal Render Pipeline with separate PC/Mobile renderer assets (`Assets/Settings/*`)

## Code Conventions
- **Language**: C# 9.0
- **Use registries / `GameServices`** instead of `FindObjectOfType`, `FindFirstObjectByType`, `FindObjectsByType`, `FindObjectsOfType`, or `GameObject.FindGameObjectWithTag` in hot paths. All such lookups have been removed from active source.
- **Coroutines**: Cache `WaitForSeconds` (many allocations in `BeelzitaManager`, `CueStickController`)
- **Events over polling**: Several `Update()` loops poll state that should be event-driven

## Common Tasks
| Task | How |
|------|-----|
| Add new character skill | Create `ScriptableObject` under `Assets/Script/PlayscenePVP1D/{Character}/`, inherit `BaseSkills`, wire into `PlayerSkillController` loadout |
| Modify game rules | Edit `PocketTowPs.HandleStrokeResult()` or `GameRules` subclasses (`EightBallRules`, `NineBallGameRules`) |
| Change UI flow | Modify `GameManager` coroutines or `UIFlowManager` |
| Adjust physics | `CueStickController.hitForceAmount`, `stopThreshold`, `CueBallController` |
| Add a new registry | Follow `BallRegistry` pattern: static class with `All`/`Active` `IReadOnlyList`, self-register in component `Awake`/`OnDestroy` |

## Gotchas
- **Scene loading**: `SceneLoader.Instance.LoadScene()` used throughout — singleton pattern
- **Input**: New Input System + legacy `Input.GetMouseButton` mixed (`CueStickInput`)
- **PlayerPrefs keys**: `PocketedBallsSaved`, `RacksCountSaved` (typo in legacy code: `PocketdBallsSaved`)
- **Time.scale**: Paused via `Time.timeScale = 0f` in multiple places — ensure `UnlockShotProcess()` resets
- **Visual Scripting**: Some logic in graphs — check `Assets/` for `.asset` graphs

## Directory Structure (scripts only)
```
Assets/Script/
├── Core/                      # Registries, GameServices, StaminaManager
├── HomeScript/                # Main menu, character select, mode select
│   ├── HomeScreen/            # UI, flow, spawner
│   ├── Character/             # ScriptableObjects: CharacterSO, SkillSlotSO, SkillVariantSO
│   └── LoadingScreen/
├── PlayscenePVP1D/            # Core gameplay
│   ├── Cue/                   # CueStickController, CueShotController, CueBallController, input
│   ├── Pocket/                # PocketTowPs (rules), TurnManager, BallPocketHandler, GameRules, PocketDetector, PocketTrigger, HoleLogicRegistry
│   ├── Beelzita/              # Character 1 skills & manager, BeelzitaBallBehaviorRegistry
│   ├── Glaszek/               # Character 2 skills & manager
│   ├── TakeDamage/            # BallHealth, BallHealthRegistry, IDamageable, BallCollisionDamage
│   ├── PlayerSkillControllerRegistry.cs
│   └── *.cs                   # BallNo, BallRegistry, Aiming, TargetBallFinder, NineBallRules
├── SkillsChoosed/             # SkillSelectionManager, SkillSelectionState, SkillSelectionUI + renderers
├── Editor/                    # PlayFromHomeScene (editor-only)
└── *.cs                       # Registries, StaminaManager
```

## External Dependencies
- `PinePie.SimpleJoystick` (local package at `Assets/PinePie/Simple Joystick/`)
- TextMesh Pro, Cinemachine, Input System, URP, AI Navigation, Visual Scripting
