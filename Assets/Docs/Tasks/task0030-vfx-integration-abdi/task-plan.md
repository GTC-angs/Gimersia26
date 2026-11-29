# TASK-0030 — VFX Integration

## Goal

Semua VFX yang sudah dibuat teman ter-load otomatis & terpicu dari event gameplay tanpa drag manual.

## VFX yang ditemukan (`Assets/Resources/Prefab/Vfx/Prefab/`)

| Prefab | Dipakai untuk |
|---|---|
| `BubbleBlupBlup` | Bersih noda basah (wet mop) |
| `ClingCling` | Snap sukses / kemenangan |
| `DropSnap` | Furnitur masuk drop-zone |
| `DustNyapu (WIP)` | Menyapu noda debu |
| `MovementDust` | Air dash / movement |
| `PlacementDust` | Barang diletakkan / drop |

Materi pendukung: `Material/Lov.mat`, `New Material*.mat`, `star1.png`, `star2.png`, `dust_part_512Face.fbx`.

## Scope

- `VFXManager.cs`: singleton, `Resources.LoadAll<GameObject>("Prefab/Vfx/Prefab")`, klasifikasi nama → `VfxKey`, object pool 6 per key, auto-return saat particle selesai.
- `GameVfxBridge.cs`: subscribe event dash, clean tick (dust/wet), drop, snap, win.
- Komponen dipasang di `Managers` scene `_agent`.

## Out of scope

- Membuat VFX baru / mengubah prefab teman, UI Pause & Level Select (permintaan berikutnya), audio (task0029).

## Files expected to change

- `Assets/Resources/Scripts/System/VFXManager.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/GameVfxBridge.cs` + `.meta` (baru)
- `Assets/Scenes/testing_placement_lvl1_agent.unity`, `Assembly-CSharp.csproj`
- `Assets/Docs/Tasks/task0030-vfx-integration-abdi/*`

## Interfaces and state

- `VFXManager.Instance`, `Play(VfxKey, Vector3)`, `LoadedPrefabCount`.
- Runtime state: pool instance per key.
- Save/load: none.

## Invariants

- Tidak mengubah prefab/material VFX teman.
- Hanya scene `_agent` yang diubah; header/SceneRoots dijaga.
- Compile 0 error.

## Risks

- `DustNyapu (WIP)` masih berlabel WIP — bisa terlihat kasar; ganti prefab di Inspector bila teman selesai.
- Particle system loop/auto-destroy bergantung durasi di prefab; fallback 1.5 s dipakai bila durasi 0.

## Approval gate

- Required: Yes — diminta user eksplisit.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] `VFXManager.LoadedPrefabCount == 6`.
- [ ] VFX muncul saat dash, sapu debu, pel basah, drop, snap, menang.
- [ ] Tidak ada heap spike/GC tiap frame (pool aktif).
