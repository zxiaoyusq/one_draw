# TASK-240 Verification

Date: 2026-06-26
Unity instance: `game@8f449be4f6764976`
Unity version: `6000.5.1f1`

## Scope

- Implemented rune force accumulation from open rune hits and seal mark ticks.
- Implemented active edict cast for open rune segments and seal fields.
- Implemented mark detonation damage: `15 + 8 * markCount`, then clear marks.
- Implemented reusable force refill/spend in the same wave.
- Implemented shrine auto attack against the nearest marked enemy at `0.7s / 5 damage`.
- Added `EdictButton` to `Battle_MVP` and wired it to the runtime controller.

## Automated Checks

- `validate_script`
  - `RuneForceController.cs`: 0 errors, 0 warnings
  - `EdictController.cs`: 0 errors, 0 warnings
  - `ShrineAutoAttack.cs`: 0 errors, 0 warnings
  - `OpenRuneRuntime.cs`: 0 errors, 0 warnings
  - `SealFieldRuntime.cs`: 0 errors, 0 warnings
- `manage_scene validate Assets/_Game/Scenes/Battle_MVP.unity`: 0 issues
- EditMode tests: 36/36 passed
- PlayMode tests: 8/8 passed
- Console errors after validation: 0

## Real Play Mode Acceptance

```text
TASK-240 PlayMode acceptance=PASS; beforeButton=False; readyButton=True; cast1=True; afterCast1Health=69; afterCast1Marks=0; afterCast1Force=0; cast2=True; afterCast2Health=46; afterCast2Force=0; shrineShot=True; afterShrineHealth=41; activeSegments=1; edictCasts=2
```

Screenshot: `artifacts/evals/TASK-240/playmode_acceptance.png`

## Deferred By Scope

- Full fire+wind whirlwind VFX remains a TASK-420 feedback item; TASK-240 keeps the existing TASK-230 combo marker and records the combo center placeholder.
- Blessings, Boss, formal 6-wave balance, result flow, and tutorial are still later tasks.
