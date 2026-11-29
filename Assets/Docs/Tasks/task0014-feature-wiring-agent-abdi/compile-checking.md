# Compile Checking & Manual Test — TASK-0014

## Goal

Verifikasi 3 mekanik yang baru di-wire ke scene `_agent`.

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka (jika gagal load, backup: `Temp/opencode/testing_placement_lvl1_agent.before-features2.unity`).
- URP Decal Renderer Feature aktif (untuk noda).
- Material `M_ToonObj` ada di `Assets/ShaderGraph/`.

## Langkah tes

1. Play. Dekati noda di `SpotsCleaning` dengan P1 (WASD + F) — noda Dust harus memudar; saat 95% langsung hilang.
2. Ulangi dengan P2 (Arrow + Numpad0) untuk noda Spill/Puddle (Mop).
3. Lihat 8 objek berserakan: harus tampil dengan shader toon (band bayang + rim emas). Isi `_BaseMap` di material bila ingin tekstur.
4. Awal level: kamera Overview ~3 detik; lalu Shared. Pindahkan P2 jauh > 9 m atau ke ruangan lain → split vertikal.
5. Cek Console tidak ada error `PlayerCleaner`/`DynamicCameraController`/material.

## Output yang diharapkan

- Cleaning berfungsi & 95% auto-complete.
- Toon material terlihat.
- Kamera mengikuti parameter baru.

## Jika gagal

- **Tidak bisa bersih:** cek komponen `PlayerCleaner` aktif di player, `_currentTool` sesuai noda (Dust→Broom, Spill/Puddle→Mop), tombol F/Numpad0.
- **Toon tidak tampil:** cek `M_ToonObj` m_Shader guid = shader `ToonShader_Obj`; `ToonRamp.hlsl` ada dan `ToonRamp_float` terdefinisi.
- **Tween/outline error:** unrelated; lihat task shader yang sesuai.
- **Kamera aneh:** klik kanan `DynamicCameraController` → Reset untuk memastikan referensi P1/P2/camera masih valid, lalu isi ulang angka dari `task-plan.md`.
- **Scene gagal load:** restore backup di atas.
