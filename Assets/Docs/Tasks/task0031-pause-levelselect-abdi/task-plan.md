# TASK-0031 — Pause UI & Level Select

## Goal

Pause via Esc/Start dengan tombol Resume, Restart, Level Select, Settings (volume), Quit; Level Select menampilkan 4 stage dan memuat scene yang sesuai.

## User behavior

- Esc / Gamepad Start membuka panel PAUSE; timeScale = 0 & timer berhenti.
- Settings: Master/SFX/Music +/- mengubah volume AudioManager secara langsung.
- Level Select: 4 tombol stage; Stage 1 memuat `testing_placement_lvl1_agent`.
- Quit: keluar play mode di Editor / Application.Quit di build.

## Evidence

- Code/asset: `PauseMenuUI.cs`, `PauseInput.cs`, `LevelSelectUI.cs`, `LevelProgressionManager.cs`, `AudioManager.cs`
- Technical design: `Pretelan Seluruh System Mekanik.md` §4.4.3–4.4.6, `GDD.md` §12, `Art Direction.md` §14
- Current gap: belum ada script & panel Pause/Level Select/Settings.

## Scope

### In scope

- Script PauseMenuUI, PauseInput (New Input System), LevelSelectUI.
- Panel `PausePanel`, `SettingsPanel`, `LevelSelectPanel` di-author di Canvas (awalnya nonaktif) + tombol & label.
- Tombol di-bind runtime via nama (`Btn_Resume`, `Stage0`...), tidak perlu persistent call YAML.
- Override `_stages` LevelProgressionManager: Stage 1 → scene agent & unlock.

### Out of scope

- Main menu scene, save/unlock persist, animasi tween panel, gamepad cursor visual kustom, ikon khusus.

## Files expected to change

- `Assets/Resources/Scripts/System/PauseMenuUI.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/PauseInput.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/LevelSelectUI.cs` + `.meta` (baru)
- `Assets/Scenes/testing_placement_lvl1_agent.unity`, `Assembly-CSharp.csproj`
- `Assets/Docs/Tasks/task0031-pause-levelselect-abdi/*`

## Interfaces and state

- Public API: `PauseMenuUI.TogglePause/Pause/Resume/Restart/OpenSettings/OpenLevelSelect/Quit`.
- Runtime state: `_isPaused`, `Time.timeScale`, volume cache.
- Save/load: none.
- Scene impact: 3 panel + tombol + 3 komponen.

## Invariants

- Hanya scene `_agent` yang diubah; `.meta` existing utuh.
- New Input System saja (Escape/Start), bukan legacy Input.
- Compile 0 error; YAML valid & SceneRoots terakhir.

## Risks

- Tombol di-bind lewat nama: jangan rename GameObject tombol di Inspector.
- `Application.Quit()` di Editor tidak benar-benar keluar; script pakai `EditorApplication.isPlaying = false` di bawah `#if UNITY_EDITOR`.
- EventSystem harus ada di scene untuk navigasi gamepad (sudah ada).

## Approval gate

- Required: Yes — diminta user eksplisit.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Esc/Start membuka & menutup Pause; timeScale 0 saat pause.
- [ ] Settings +/- mengubah volume & terdengar.
- [ ] Level Select Stage0..3 memuat scene sesuai; Stage1 memuat scene agent.
- [ ] Quit keluar play mode.
