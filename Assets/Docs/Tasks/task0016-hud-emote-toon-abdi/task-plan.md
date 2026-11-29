# TASK-0016 — HUD, Emote Input & Toon Tuning

## Goal

1. Pemain bisa memicu emote (Hug/HighFive/Cheer/Tease) lewat input radial sederhana.
2. HUD timer digital tampil di Canvas & update otomatis.
3. Fullscreen toon terlihat jelas (material ditune).

## User behavior

- P1: tahan `Q`, tekan `A`/`D` untuk ganti emote, lepas `Q` → eksekusi. P2: `Numpad .` + `Numpad1/2`. Gamepad: LB + d-pad/stick.
- Timer `03 : 00` di bagian atas layar, merah & berdenyut saat < 30 s.
- Warna layar lebih cel (posterize kuat) dibanding sebelumnya "kurang kerasa".

## Evidence

- Code/asset: `PartnerEmoteController.cs` (baru), scene `_agent`, `Shader Graphs_ToonShader_Fullscreen.mat`, `Assets/Settings/PC_Renderer.asset` (FullScreenPassRendererFeature sudah terpasang)
- Technical design: `GDD.md` §15 (emote), `Pretelan Seluruh System Mekanik.md` §4.1.1 (WallClockTimerUI), `Art Direction.md` §14 (UI), task0010/0014/0015
- Current gap: `MoodChemistrySystem.TryExecuteHug/HighFive` belum punya trigger input; Canvas kosong; material `_Intensity` 0.28 & `_Steps` 13.7 (efek lemah).

## Scope

### In scope

- Script baru `PartnerEmoteController` (New Input System) + komponen di P1/P2.
- GameObject `HUD_Timer` (RectTransform + CanvasRenderer + TMP Text + WallClockTimerUI) anak Canvas.
- Tune material: `_Steps 6`, `_Intensity 0.85`, `_Saturation 1.35`, `_Contrast 1.15`.

### Out of scope

- Cleanliness meter / task checklist / mood gauge UI penuh (masih kosong/partial).
- Emote wheel visual radial (saat ini hanya cycling via A/D + umpan balik mood).
- Perubahan renderer feature (sudah ada & aktif dengan material yang sama).

## Technical approach

Script baru dibuat dengan SRP; scene dipatch dengan menjaga header YAML dan `SceneRoots` terakhir. TMP Text memakai font default `LiberationSans SDF`. Material di-edit langsung (nilai float).

## Files expected to change

- `Assets/Resources/Scripts/System/PartnerEmoteController.cs` + `.meta` (baru)
- `Assets/Scenes/testing_placement_lvl1_agent.unity`
- `Assets/ShaderGraph/Shader Graphs_ToonShader_Fullscreen.mat`
- `Assembly-CSharp.csproj` (Compile item baru)
- `Assets/Docs/Tasks/task0016-hud-emote-toon-abdi/*`

## Interfaces and state

- Public API/type changes: `PartnerEmoteController.Execute(EmoteType)` publik untuk UI/debug.
- Runtime state changes: seleksi emote saat hold.
- Save/load impact: none.
- Scene/Inspector impact: komponen baru di player; HUD_Timer baru; material langsung aktif.
- Events and dependencies: `MoodChemistrySystem.ModifyMood/TryExecuteHug/TryExecuteHighFive`.

## Invariants

- Hanya New Input System; tidak ada legacy Input.
- Hanya scene `_agent` yang diubah; `.meta` existing tidak disentuh.
- 1 fileID unik; SceneRoots tetap blok terakhir.

## Risks

- TMP Text dibuat minimal; bila Unity mengeluh, tambahkan referensi font/material lengkap di Inspector.
- Emote Cheer/Tease langsung memanggil `ModifyMood` tanpa cooldown tambahan (cooldown baru ada di Hug/HighFive).
- `_Intensity 0.85` mungkin terlalu kuat — sesuaikan di material saat playtest.

## Approval gate

- Required: Yes
- Reason: script baru + wiring scene + material produksi; diminta user ("gas banggg next2").
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [x] Compile 0 error.
- [x] Scene valid; komponen emote 2×; HUD_Timer ada.
- [ ] Smoke test: emote menaikkan mood; timer tampil & merah < 30 s; toon lebih jelas.
