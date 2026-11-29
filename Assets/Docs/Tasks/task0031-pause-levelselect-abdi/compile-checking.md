# Compile Checking & Manual Test — TASK-0031

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka; backup: `Temp/opencode/testing_placement_lvl1_agent.before-vfx-ui.unity`.
- Console terbuka.

## Langkah tes

1. Play, tekan Escape (atau Start gamepad) → panel PAUSE muncul, timer berhenti.
2. Klik Settings → panel SETTINGS; tekan Master +/-, SFX +/-, Music +/-; dengarkan perubahan volume.
3. Klik Back, lalu Level Select → panel PILIH LEVEL dengan 4 tombol stage.
4. Klik Stage1 → scene `testing_placement_lvl1_agent` dimuat ulang.
5. Klik Restart dari Pause → scene dimuat ulang.
6. Klik Quit → Editor keluar play mode.

## Output yang diharapkan

Tidak ada error Console; timeScale kembali 1 saat Resume/Restart.

## Jika gagal

- Cek komponen PauseMenuUI/LevelSelectUI di Canvas & PauseInput di Managers.
- Cek nama tombol persis (`Btn_Resume`, `Stage0`, dst).
- Jika gamepad tidak bisa navigasi, cek EventSystem & first selected.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
