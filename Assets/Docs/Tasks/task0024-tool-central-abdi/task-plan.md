# TASK — Centralized Tool Semantics

## Goal

Semua pengecekan tool terpusat di PlayerToolSwitcher dan dipakai PlayerCleaner/PlayerThrowController/PlayerInteractionController.

## User behavior

Satu sumber kebenaran tool: Hand=Angkat/Lempar, Broom/Kemoceng=Debu, Pel=Noda basah; diterapkan saat seleksi wheel.

## Evidence

- Pretelan Seluruh System Mekanik.md §1.3/§2.1
- GDD.md §5.2
- DataStruct.cs (GrimeLevel/CleaningToolType)

## Scope

### In scope

- PlayerToolSwitcher: CanGrab, CanThrow, CanClean(GrimeLevel), ToolName.
- Saat wheel Tool dilepas → CurrentTool berubah & langsung diteruskan ke PlayerCleaner.SetTool.
- PlayerCleaner.CleanStep menolak noda yang tidak cocok dengan tool aktif.
- PlayerThrowController hanya mengisi charge saat tool = Hand.
- PlayerInteractionController hanya mengangkat saat tool = Hand.

### Out of scope

Perubahan di luar file yang tercantum; scene/prefab selain `testing_placement_lvl1_agent`.

## Files expected to change

- `Assets/Resources/Scripts/System/PlayerToolSwitcher.cs`
- `Assets/Resources/Scripts/System/PlayerCleaner.cs`
- `Assets/Script/CCC/PlayerThrowController.cs`
- `Assets/Script/CCC/PlayerInteractionController.cs`

## Interfaces and state

- Public API/type changes: sesuai perubahan script pada task ini.
- Runtime state changes: status tool/wheel/kaca/aim/performance.
- Save/load impact: none.
- Scene/Inspector impact: komponen & referensi baru di scene `_agent`.

## Invariants

- Hanya scene `_agent` & aset yang disebut yang diubah; `.meta` existing tidak disentuh.
- Strictly NO AI-generated assets.
- Compile bersih, YAML valid, `SceneRoots` tetap blok terakhir.

## Risks

- GrimeSpot.ApplyCleaning masih punya validasi tool lokal sebagai lapisan kedua (aman).

## Approval gate

- Required: Yes
- Reason: diminta eksplisit user.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Pilih Pel → PlayerCleaner._currentTool = Mop.
- [ ] Dengan Pel aktif, E tidak mengangkat & G tidak melempar.
- [ ] Broom membersihkan Dust; Pel membersihkan Spill/Puddle.
