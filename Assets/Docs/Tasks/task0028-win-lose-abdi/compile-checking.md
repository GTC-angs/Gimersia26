# Compile Checking & Manual Test — TASK-0028

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka; backup: `Temp/opencode/testing_placement_lvl1_agent.before-outcome.unity`.
- Console terbuka.

## Langkah tes

1. Play. Biarkan timer habis → panel `TAMU DATANG!` muncul; Console mencatat pesan lose.
2. Restart scene. Bersihkan semua noda (perhatikan meter kebersihan 100%).
3. Pastikan 9 drop-zone terisi (8 barang + TV Tabung) → panel `RUMAH RAPI!` muncul dengan bintang & koin.
4. Cek `LevelOutcomeManager.Stars/Coins` di Inspector; cek timer berhenti.
5. Coba selesaikan dengan sisa waktu >30% & mood ≥70 → 3 bintang; tanpa syarat itu → 1–2 bintang.

## Output yang diharapkan

- Win/lose terpicu tepat satu kali; panel sesuai hasil; tidak ada error Console.

## Jika gagal

- **Win tidak terpicu:** cek `CleanlinessRatio >= 0.999` & `DropZoneManager.AllZonesOccupied == true`; atau matikan `_requireAllDropZones` untuk debug.
- **Panel kosong:** cek `LevelOutcomeUI._titleText/_detailText/_panel` tidak null di Inspector.
- **Timer tetap jalan setelah menang:** `LevelTimeManager.StopTimer()` dipanggil saat win — cek Console.
- **Scene error:** restore backup.
