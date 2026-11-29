# Compile Checking & Manual Test — TASK-0015

## Goal

Verifikasi mood, timer/progression, dan OOB recovery di scene `_agent`.

## Prasyarat

- Scene terbuka; backup: `Temp/opencode/testing_placement_lvl1_agent.before-features3.unity`.
- Console Unity terbuka.

## Langkah tes

1. Play. Pilih P1, lihat komponen `MoodChemistrySystem` di Inspector — `CurrentMood` awal 60.
2. Tunggu ~16 detik tanpa aksi → mood turun ~2 (decay 1 per 8 detik). Cek `PlayerMovementController` membaca `MoveSpeedMultiplier` saat mood < 25 (bisa dipaksa lewat Inspector).
3. `LevelTimeManager` di `Managers`: sisa waktu berkurang dari 180; di bawah 30 detik event kritikal terpicu.
4. Lempar satu objek movable ke bawah Y=-10 (atau set posisinya via Inspector saat play) → `ItemOutOfBoundsRecoverer` mengembalikannya ke posisi awal.
5. Cek Console tidak ada error `MoodChemistrySystem`/`LevelTimeManager`/`ItemOutOfBoundsRecoverer`.

## Output yang diharapkan

- Mood decay berjalan; timer hitung mundur; OOB recover bekerja.

## Jika gagal

- **Mood tidak berubah:** cek komponen aktif; `_decayInterval` 8, `_decayAmount` 1; `PlayerMovementController` tidak meng-overwrite multiplier.
- **Timer tidak jalan:** `LevelTimeManager._autoStart = 1`; singleton tidak duplikat (hanya satu di scene).
- **OOB tidak recover:** cek `_deathYThreshold` -10, `_autoTrackAllRigidbodies = 1`, layer mask tidak 0.
- **Ingin coba hug/high-five:** panggil `TryExecuteHug()`/`TryExecuteHighFive()` lewat tombol UI sementara atau Inspector debug — input wheel belum di-wire (task0016).
- **Scene gagal load:** restore backup.
