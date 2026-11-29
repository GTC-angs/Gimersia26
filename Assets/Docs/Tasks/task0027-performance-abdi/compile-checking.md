# Compile Checking & Manual Test — Performance Saving Setup

## Goal

Panduan verifikasi performance saving setup di Unity Editor.

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka.
- Backup: `C:/Users/ASUS/AppData/Local/Temp/opencode/testing_placement_lvl1_agent.before-batch5.unity`.

## Langkah tes

1. Play & cek Stats panel (FPS, draw call).
2. Cek PC_Renderer feature SSAO = inactive.
3. Bake occlusion di Editor bila ingin culling penuh.

## Output yang diharapkan

Semua acceptance criteria di `task-plan.md` terpenuhi tanpa error Console.

## Jika gagal

- Cek komponen terkait di Inspector (referensi tidak null).
- Cek Console untuk error spesifik.
- Jika scene gagal load, restore backup di atas.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
