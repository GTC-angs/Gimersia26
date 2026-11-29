# TASK-0014 — Feature Wiring Batch 2 (Scene Agent)

## Goal

Menghubungkan 3 mekanik dari folder Tasks ke scene `testing_placement_lvl1_agent`:
1. Sanitasi: `PlayerCleaner` aktif di P1 & P2 (task0005/0006).
2. Toon material: `M_ToonObj` (task0012) terpasang pada 8 objek yang dibersihkan.
3. Kamera dinamis: parameter diselaraskan dengan `Art Direction.md` §3.1 (task0004).

## User behavior

- P1 menekan F / P2 menekan Numpad0 di dekat noda → noda memudar; 95% otomatis tuntas.
- Objek berserakan tampil dengan shader toon (texture input + shadow tint + rim).
- Kamera Overview 3 detik (FOV 30°, 22 m), Shared FOV 30°, split saat jarak > 9 m.

## Evidence

- Code/asset: `Assets/Scenes/testing_placement_lvl1_agent.unity`, `Assets/ShaderGraph/M_ToonObj.mat` (baru)
- Technical design: `GDD.md` §5.2/§8, `Art Direction.md` §3.1, `Pretelan Seluruh System Mekanik.md` §1.6/§2.1, task0005/0006/0004/0012
- Current gap sebelum patch: `CleaningSystemManager` & 7 GrimeSpot sudah ada, tetapi `PlayerCleaner` tidak ada di scene; material toon belum dipakai; kamera punya `_yaw 15`, `_pitch 75`, `_sharedFov 50`, `_splitDistanceThreshold 8` (tidak sesuai spec).

## Scope

### In scope

- Tambah komponen `PlayerCleaner` via override scene pada P1 (radius 0.9 m, 3.0 s, tool Broom) dan P2 (radius 1.5 m, 0.8 s, tool Mop).
- Buat material `M_ToonObj` (shader `ToonShader_Obj`) + override `m_Materials.Array.data[0]` pada 8 objek.
- Update field kamera: yaw 45, pitch 52, overview 22 m/30°, shared FOV 30°, split threshold 9 m, split FOV 30°.

### Out of scope

- Mood/chemistry (tidak punya task folder & script wiring), UI/HUD, renderer feature fullscreen, scene lain, prefab, `.meta` existing.

## Technical approach

Scene YAML dipatch dengan menjaga header `%YAML/%TAG` dan `SceneRoots` sebagai blok terakhir (pelajaran dari task0013). Komponen ditambahkan lewat `m_AddedComponents` + dokumen `MonoBehaviour` baru; material override memakai `propertyPath: 'm_Materials.Array.data[0]'`.

## Files expected to change

- `Assets/Scenes/testing_placement_lvl1_agent.unity`
- `Assets/ShaderGraph/M_ToonObj.mat` + `.meta` (baru)
- `Assets/Docs/Tasks/task0014-feature-wiring-agent-abdi/*`

## Interfaces and state

- Public API/type changes: none.
- Runtime state changes: `PlayerCleaner` di dua player; material renderer 8 objek; field kamera.
- Save/load impact: none.
- Scene/Inspector impact: wiring selesai; texture `_BaseMap` bisa diganti manual.

## Invariants

- Hanya file scene `_agent` yang diubah.
- Tidak ada duplikat fileID; semua referensi resolvable.
- Tidak mengubah prefab/.meta yang sudah ada.

## Risks

- Tool bawaan: P1=Broom hanya membersihkan Dust; P2=Mop untuk Spill/Puddle. Ganti tool lewat Inspector bila diperlukan.
- Material default `_BaseMap` belum ada texture; isi di Inspector untuk hasil warna sesuai palet.
- Decal renderer feature harus aktif agar noda tampil (sudah ada di project).

## Approval gate

- Required: Yes
- Reason: wiring scene + aset material baru; diminta eksplisit user ("Next sambungin fitur lainnya bang gas").
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [x] Compile 0 error.
- [x] Scene YAML valid (header, SceneRoots terakhir, 0 duplicate id, 0 referensi rusak).
- [ ] Smoke test: bersihkan noda dengan F/Numpad0; 95% auto-complete.
- [ ] Smoke test: 8 objek tampil toon; kamera transisi sesuai spec.
