# TASK-0015 — Feature Wiring Batch 3 (Scene Agent)

## Goal

Menghubungkan 3 sistem runtime ke scene `testing_placement_lvl1_agent`: mood/chemistry per pemain, level time + progression, dan recovery barang keluar batas.

## User behavior

- Mood tiap pemain mulai 60, turun tiap 8 detik, naik lewat `ModifyMood`/hug/high-five; kecepatan jalan terpengaruh saat mood < 25 (sudah dibaca `PlayerMovementController`).
- Timer level 180 detik berjalan otomatis; status kritis < 30 detik; progression 4 stage siap dipanggil.
- Barang yang jatuh di bawah Y=-10 otomatis kembali ke posisi awal (anti-softlock untuk 82 objek fisik baru).

## Evidence

- Code/asset: `MoodChemistrySystem.cs`, `LevelTimeManager.cs`, `LevelProgressionManager.cs`, `ItemOutOfBoundsRecoverer.cs`, scene `_agent`
- Technical design: `GDD.md` §15 (Mood & Chemistry), `Pretelan Seluruh System Mekanik.md` §2.3/§2.4 (OOB recovery), `GDD.md` §12 (Sprint timeline), task0013/0014
- Current gap: ketiga script sudah ada tetapi tidak ada komponen di scene.

## Scope

### In scope

- `MoodChemistrySystem` ditambahkan ke P1 & P2 via scene override (default: mood 60, decay 1/8 detik, annoyed < 25, hug +50, high-five +25).
- `LevelTimeManager` (180 s, threshold 30 s, autoStart), `LevelProgressionManager`, `ItemOutOfBoundsRecoverer` (auto-track, deathY -10) ditambahkan ke GameObject `Managers`.

### Out of scope

- Input emote (radial wheel) & UI mood gauge — public method `TryExecuteHug`/`TryExecuteHighFive` sudah tersedia,trigger UI/input menyusul.
- Scene lain, prefab, `.meta` existing, renderer feature toon.

## Technical approach

Scene YAML dipatch dengan menjaga header `%YAML/%TAG`, `SceneRoots` sebagai blok terakhir, dan tidak ada sequence kosong. Komponen player ditambahkan lewat `m_AddedComponents`; komponen manager ditambahkan ke `m_Component` GameObject `Managers`.

## Files expected to change

- `Assets/Scenes/testing_placement_lvl1_agent.unity`
- `Assets/Docs/Tasks/task0015-feature-wiring-batch3-abdi/*`

## Interfaces and state

- Public API/type changes: none.
- Runtime state changes: mood per player, timer 180 s, stage index 0, tracked rigidbodies.
- Save/load impact: none (SaveLoadSystem belum di-wire).
- Scene/Inspector impact: komponen baru terlihat di Inspector; VFX prefab hug/high-five/smoke masih kosong.

## Invariants

- Hanya scene `_agent` yang diubah.
- Tidak ada duplikat fileID / referensi rusak.
- Tidak mengubah API kode.

## Risks

- Tanpa input emote, mood hanya turun; naik lewat API sampai UI/input wiring.
- `ItemOutOfBoundsRecoverer._recoverableLayerMask` diset semua layer; aman untuk test.
- `LevelProgressionManager.LoadStage` memuat scene `testing_placement_lvl1` (non-agent) — developer harus arahkan ke scene `_agent` bila ingin konsisten.

## Approval gate

- Required: Yes
- Reason: wiring scene lanjutan; diminta user ("lanjut").
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [x] Compile 0 error, scene valid.
- [ ] Smoke test: mood decay, timer hitung mundur, barang OOB kembali.
