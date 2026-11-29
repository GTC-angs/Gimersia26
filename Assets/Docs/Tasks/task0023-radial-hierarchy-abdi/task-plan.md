# TASK — Radial UI Hierarchy (Editor-authored)

## Goal

Wheel Emote & Tool bisa diedit langsung di Hierarchy (Canvas World-Space), tidak dibuat saat game berjalan.

## User behavior

Memindahkan pembuatan wheel radial dari runtime ke Hierarchy scene; script hanya menggerakkan & mewarnai.

## Evidence

- GDD.md §15
- Art Direction.md §14
- task0017

## Scope

### In scope

- RadialMenuUI tidak lagi membuat Canvas/Image/Text saat Awake; memakai referensi _wheelRoot/_slices/_labels/_hub/_hubLabel.
- 4 Canvas World-Space (Radial_P1_Emote, P1_Tool, P2_Emote, P2_Tool) dibuat di Hierarchy scene dengan 4 slice + 4 label + hub.
- Sprite irisan tetap digenerate via Texture2D (bukan aset AI), tetapi object UI sudah ada di Editor.

### Out of scope

Perubahan di luar file yang tercantum; scene/prefab selain `testing_placement_lvl1_agent`.

## Files expected to change

- `Assets/Resources/Scripts/System/RadialMenuUI.cs`
- `Assets/Scenes/testing_placement_lvl1_agent.unity`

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

- SpriteNB: sprite dibuat di Awake & belum tersimpan sebagai aset; aman tapi tidak bisa diedit di Inspector.

## Approval gate

- Required: Yes
- Reason: diminta eksplisit user.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Hirarki Radial_* terlihat di Editor saat scene dibuka.
- [ ] Saat play tidak ada GameObject baru dibuat oleh RadialMenuUI.
- [ ] Wheel muncul sesuai mode (Emote/Tool) & highlight seleksi.
