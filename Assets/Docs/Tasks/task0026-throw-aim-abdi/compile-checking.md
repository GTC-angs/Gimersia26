# Compile Checking & Manual Test — Throw Aim Visual

## Goal

Panduan verifikasi throw aim visual di Unity Editor.

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka.
- Backup: `C:/Users/ASUS/AppData/Local/Temp/opencode/testing_placement_lvl1_agent.before-batch5.unity`.

## Langkah tes

1. Ambil barang ringan, tahan G, amati garis.
2. Arahkan ke dinding & ke ruang terbuka, bandingkan akhir garis.
3. Lepas, cek barang mengikuti lintasan.

## Output yang diharapkan

Semua acceptance criteria di `task-plan.md` terpenuhi tanpa error Console.

## Jika gagal

- Cek komponen terkait di Inspector (referensi tidak null).
- Cek Console untuk error spesifik.
- Jika scene gagal load, restore backup di atas.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
