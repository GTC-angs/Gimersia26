# Compile Checking & Manual Test — Centralized Tool Semantics

## Goal

Panduan verifikasi centralized tool semantics di Unity Editor.

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka.
- Backup: `C:/Users/ASUS/AppData/Local/Temp/opencode/testing_placement_lvl1_agent.before-batch5.unity`.

## Langkah tes

1. Play, tahan R → pilih Pel → lepas.
2. Cek Inspector PlayerCleaner._currentTool = 3 (Mop).
3. Coba bersihkan noda debu dengan Pel (tidak memudar) & noda basah dengan Pel (mudar).

## Output yang diharapkan

Semua acceptance criteria di `task-plan.md` terpenuhi tanpa error Console.

## Jika gagal

- Cek komponen terkait di Inspector (referensi tidak null).
- Cek Console untuk error spesifik.
- Jika scene gagal load, restore backup di atas.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
