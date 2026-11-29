# TASK-0017 — Radial UI (Emote & Tool) + Jump Fix

## Goal

1. Jump P1 memakai `Space` / Gamepad South, P2 `Numpad0` / South — konsisten dengan `InputSystem_Actions`.
2. UI radial Emote & Switch Tool bergaya GTA V, Canvas World-Space, muncul di dekat masing-masing player saat tombol ditahan.

## User behavior

- Tahan `Q` (P1) / `Numpad .` (P2) → wheel Emote 4 irisan di atas kepala; `A`/`D` memilih; lepas → eksekusi.
- Tahan `R` (P1) / `Numpad3` (P2) → wheel Tool (Tangan/Sapu/Pel/Kemoceng); `A`/`D` memilih; lepas → pakai tool.
- Wheel menghadap kamera, mengikuti player, irisan terpilih membesar & menyala.

## Evidence

- Code/asset: `RadialMenuUI.cs` (baru), `PartnerEmoteController.cs`, `PlayerToolSwitcher.cs`, `PlayerMovementController.cs`, scene `_agent`
- Technical design: `GDD.md` §15 (emote), `Pretelan Seluruh System Mekanik.md`, `Art Direction.md` §14 (UI palet)
- Current gap: jump P1 masih `Q` (bentrok emote), `PlayerToolSwitcher` dulu langsung cycle tanpa wheel, belum ada UI radial.

## Scope

### In scope

- Override scene: P1 `_keyJump = Space(1)`, `_padJump = South(6)`; P2 sudah `Numpad0(84)`/South.
- `PlayerToolSwitcher` diubah ke model hold-to-open + seleksi + commit saat lepas; property `IsWheelOpen`/`PendingTool`.
- `PartnerEmoteController` expose `IsWheelOpen`/`Selection`.
- `RadialMenuUI`: Canvas World-Space, 4 wedge sprite dibuat via kode (Texture2D), label TMP, highlight seleksi, billboard ke kamera. 2 komponen per player (Emote & Tool).

### Out of scope

- Ikon artistik asli (sprite digenerate dari kode, bukan AI), suara wheel, animasi tween lanjutan.
- Scene/prefab lain, `.meta` existing.

## Technical approach

Wedge sprite dibuat dengan `Texture2D` + math sudut (tanpa aset gambar). Canvas `RenderMode.WorldSpace`, scale 0.0035, posisi `player + (0,1.7,0)`, billboard tiap `LateUpdate`. Visibility & seleksi dibaca dari controller via polling.

## Files expected to change

- `Assets/Resources/Scripts/System/RadialMenuUI.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/PartnerEmoteController.cs`
- `Assets/Resources/Scripts/System/PlayerToolSwitcher.cs`
- `Assets/Scenes/testing_placement_lvl1_agent.unity`
- `Assembly-CSharp.csproj`
- `Assets/Docs/Tasks/task0017-radial-ui-controls-abdi/*`

## Interfaces and state

- Public API/type changes: `PartnerEmoteController.IsWheelOpen/Selection`, `PlayerToolSwitcher.IsWheelOpen/PendingTool`, `RadialMenuUI.WheelMode`.
- Runtime state changes: wheel open flag & pending selection.
- Save/load impact: none.
- Scene/Inspector impact: 4 komponen RadialMenuUI baru; override jump P1.

## Invariants

- Hanya scene `_agent` yang diubah; header YAML & SceneRoots dijaga.
- Tidak ada aset AI; sprite dibuat prosedural.
- New Input System saja.

## Risks

- `TMP_Settings.defaultFontAsset` bisa null di project tertentu → label kosong (aman, tidak error).
- Canvas world-space bisa tertutup geometry; sortingOrder 40 dipakai.
- Hold `R` bentrok dengan dwell keyboard lama — sudah disesuaikan.

## Approval gate

- Required: Yes
- Reason: UI baru + perbaikan kontrol; diminta user eksplisit.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [x] Compile 0 error, scene valid.
- [ ] Smoke test: jump Space/South, wheel emote & tool muncul & memilih.
