# Compile Checking & Manual Test — Radial UI Hierarchy (Editor-authored)

## Goal

Panduan verifikasi radial ui hierarchy (editor-authored) di Unity Editor.

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka.
- Backup: `C:/Users/ASUS/AppData/Local/Temp/opencode/testing_placement_lvl1_agent.before-batch5.unity`.

## Langkah tes

1. Buka scene, cek 4 root Radial_* di Hierarchy.
2. Play, tahan Q/R (P1) & Numpad./Numpad3 (P2).
3. Ubah posisi/ukuran Canvas di Editor, lihat perubahan langsung.

## Output yang diharapkan

Semua acceptance criteria di `task-plan.md` terpenuhi tanpa error Console.

## Jika gagal

- Cek komponen terkait di Inspector (referensi tidak null).
- Cek Console untuk error spesifik.
- Jika scene gagal load, restore backup di atas.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
