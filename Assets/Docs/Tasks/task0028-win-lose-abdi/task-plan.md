# TASK-0028 — Win & Lose Condition

## Goal

Menang saat seluruh noda bersih (≥99.9%) dan semua drop-zone terisi sebelum waktu habis; kalah (soft) saat timer mencapai 00:00 (tamu datang). Hitung bintang & koin sesuai GDD §15.9.

## User behavior

- Selesaikan misi tepat waktu → panel `RUMAH RAPI!` + bintang + koin; timer dihentikan.
- Waktu habis → panel `TAMU DATANG!`; tidak ada hard game over (konsisten GDD §13), pemain bisa restart manual.

## Evidence

- Code/asset: `LevelOutcomeManager.cs`, `LevelOutcomeUI.cs`, `DropZoneManager.cs`, `LevelTimeManager.cs`, `MoodChemistrySystem.cs`, scene `_agent`
- Technical design: `GDD.md` §13 (Win/Lose), §15.9 (Score/Stars/Coins), `Pretelan Seluruh System Mekanik.md` §4.4.4
- Current gap: belum ada logika evaluasi akhir level & panel hasil.

## Scope

### In scope

- `LevelOutcomeManager`: subscribe event cleanliness, snap, timer update/timeout; evaluasi menang; hitung bintang (3/2/1) & koin (50 + 25×star + mood bonus, +10 chemistry).
- `DropZoneManager`: property `TotalZones`, `OccupiedZones`, `AllZonesOccupied`.
- `LevelOutcomeUI`: panel hasil di Canvas (gambar cream + judul + detail), aktif saat win/lose.
- Komponen dipasang di `Managers`; panel `OutcomePanel` di-screen Canvas (awalnya nonaktif).

### Out of scope

- Tombol restart/next level, animasi bintang bertahap, audio fanfare, UI save/load — menyusul.
- Perubahan scene selain `_agent`.

## Technical approach

Evaluasi dipicu oleh event (bukan polling Update kecuali event timer tiap detik). Win membutuhkan `CleanlinessRatio >= 0.999` && `AllZonesOccupied`. Star: 3 jika cleanliness penuh + sisa waktu ≥30% + mood ≥70; 2 jika ≥85% + ≥10% + mood ≥50; else 1. Timeout memicu lose dengan 0 star.

## Files expected to change

- `Assets/Resources/Scripts/System/LevelOutcomeManager.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/LevelOutcomeUI.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/DropZoneManager.cs`
- `Assets/Scenes/testing_placement_lvl1_agent.unity`
- `Assembly-CSharp.csproj`
- `Assets/Docs/Tasks/task0028-win-lose-abdi/*`

## Interfaces and state

- Public API/type changes: `LevelOutcomeManager.OnLevelWon(int,int)`, `OnLevelLost`, `OnOutcomeText`; `DropZoneManager.AllZonesOccupied`.
- Runtime state changes: `_finished`, `_stars`, `_coins`.
- Save/load impact: none (coin belum disimpan).
- Scene/Inspector impact: komponen di `Managers`; `OutcomePanel` di Canvas.

## Invariants

- Hanya scene `_agent` & file yang tercantum diubah; `.meta` existing utuh.
- Tidak ada aset AI; panel memakai UI standar.
- Compile bersih & YAML valid (`SceneRoots` terakhir).

## Risks

- `AllZonesOccupied` mengharuskan 9 zona (8 baru + TV) terisi; bila level sengaja punya zona kosong, matikan `_requireAllDropZones` di Inspector.
- Mood rata-rata dihitung dari semua `MoodChemistrySystem` di scene.
- Panel belum punya tombol restart — pemain keluar/reload manual.

## Approval gate

- Required: Yes
- Reason: diminta user eksplisit ("buatin win & lose conditionnya").
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [x] Compile 0 error; scene valid.
- [ ] Smoke test: bersihkan semua noda + isi semua drop zone sebelum timeout → panel menang & bintang/koin.
- [ ] Smoke test: biarkan timer habis → panel tamu datang.
