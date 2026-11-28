# TASK-0007 — Refactor WallClockTimerUI (Countdown, Pulse Anim, & Analog Needle)

## Goal

Memperbaiki dan menyempurnakan `WallClockTimerUI.cs` agar nama class sinkron dengan nama file, menghilangkan bug pembuatan Tween berulang pada `Update()`, mendukung tampilan jarum analog opsional, serta menggunakan palet warna resmi (`#251F44` dan `#C94F4F`) dengan prinsip KISS dan kode yang readable.

## User behavior

- Pemain dapat melihat timer hitung mundur digital dengan format `MM : SS` pada HUD.
- Jarum jam analog (jika dipasang) berputar secara proporsional atau per detik.
- Ketika waktu tersisa <= 30 detik:
  - Teks timer berubah warna menjadi Critical Red (`#C94F4F`).
  - Jam dinding berdenyut membal (pulse animation) menggunakan DOTween secara mulus tanpa lag/spam memory.
- Ketika game dijeda atau direset, tween dan warna kembali normal tanpa memory leak.

## Evidence

- Code/asset: `Assets/Resources/Scripts/UI/WallClockTimerUI.cs` sebelumnya bernama class `WallScriptTimer` dan memanggil `DOScale` di dalam `Update()` setiap frame saat waktu < 30 detik.
- Technical design: `Assets/Docs/Pretelan Seluruh System Mekanik.md` §4.1.1 `[P0 - CORE MVP]`.
- GDD/Art Direction: `Assets/Docs/Art Direction.md` §5 (Critical Red `#C94F4F`, Deep Plum `#251F44`).

## Scope

### In scope

- Sesuaikan nama class menjadi `WallClockTimerUI`.
- Serialized field jelas untuk `TextMeshProUGUI _timerText`, opsional `RectTransform _clockHand`, `_initialTime`, `_criticalThreshold`, `_normalColor`, `_criticalColor`.
- Logika hitung mundur waktu mandiri (autonomous) serta method publik `SetTime(float remainingSeconds)` dan `SetPaused(bool isPaused)` untuk integrasi eksternal.
- Pencegahan duplikasi tween yoyo denyut dengan boolean guard `_isWarningActive` dan cleanup saat `OnDisable`/`OnDestroy`.
- Animasi unscaled time (`.SetUpdate(true)`) agar tidak beku saat jeda.

### Out of scope

- Mengubah scene atau prefab langsung (manual oleh developer di Unity Editor).
- Logika level timer manager global yang belum ada.

## Technical approach

Menggunakan pola minimalis (KISS). Timer menghitung waktu mundur jika aktif. Method `updateDisplay(float remainingSeconds)` memformat string `MM : SS`. Saat `remainingSeconds <= _criticalThreshold`, aktifkan peringatan hanya sekali (`_isWarningActive`), ganti warna teks, dan jalankan tween pulse Yoyo yang aman.

## Files expected to change

- `Assets/Resources/Scripts/UI/WallClockTimerUI.cs`

## Interfaces and state

- Public API:
  - `public float RemainingTime { get; }`
  - `public bool IsPaused { get; set; }`
  - `public void SetTime(float seconds, bool startRunning = true)`
  - `public void SetPaused(bool paused)`
  - `public void ResetTimer()`

## Invariants

- Tidak mengubah scene, prefab, atau file `.meta`.
- Mengikuti C# naming convention (`_camelCase` serialized, `PascalCase` class/method).
- Zero compile error.

## Risks

- Referensi komponen hilang di Inspector jika nama class di-rename. Diselesaikan dengan penyesuaian nama class yang konsisten dengan nama file script `WallClockTimerUI`.

## Approval gate

- Required: Yes
- Reason: Task UI HUD Core MVP [P0].
- Approval: Approved by User, 2026-11-28.

## Acceptance criteria

- [ ] Nama class sesuai dengan nama file `WallClockTimerUI`.
- [ ] Format teks timer menampilkan `MM : SS`.
- [ ] Warna teks berubah menjadi `#C94F4F` saat sisa waktu <= 30 detik.
- [ ] Denyut DOTween Yoyo hanya dipicu sekali (tidak bertumpuk setiap frame).
- [ ] Rotasi jarum jam analog berputar halus/proporsional jika referensi dipasang.
- [ ] Tween dibersihkan secara aman pada `OnDisable` / `OnDestroy`.
- [ ] Tidak ada compile error.
