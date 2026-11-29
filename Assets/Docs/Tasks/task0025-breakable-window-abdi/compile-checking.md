# Compile Checking & Manual Test — Breakable Window (Dash Only)

## Goal

Panduan verifikasi breakable window (dash only) di Unity Editor.

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka.
- Backup: `C:/Users/ASUS/AppData/Local/Temp/opencode/testing_placement_lvl1_agent.before-batch5.unity`.

## Langkah tes

1. Play, dash ke arah jendela.
2. Cek window_solid mati & serpihan bergerak.
3. Kaca yang sudah pecah tidak bisa dipecah lagi.

## Output yang diharapkan

Semua acceptance criteria di `task-plan.md` terpenuhi tanpa error Console.

## Jika gagal

- Cek komponen terkait di Inspector (referensi tidak null).
- Cek Console untuk error spesifik.
- Jika scene gagal load, restore backup di atas.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
