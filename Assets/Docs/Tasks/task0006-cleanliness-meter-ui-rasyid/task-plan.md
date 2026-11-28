# TASK-0006 — Cleanliness Meter UI dengan Milestone 3 Bintang

## Goal

Menampilkan progres kebersihan ruangan secara realtime pada HUD melalui slider horizontal melengkung (`CleanlinessMeterUI.cs`), tersambung ke `CleaningSystemManager.OnCleanlinessRatioChanged`, dengan transisi warna gradasi dinamis dan animasi pop bintang pada milestone 70%, 85%, dan 100%.

## User behavior

- Pemain dapat melihat bar meteran kebersihan di bagian atas tengah layar yang terisi halus (smooth tween) seiring noda di ruangan dibersihkan.
- Warna bar berubah secara bertahap sesuai ambang batas kebersihan:
  - 0% – 69%: Grime Brown (`#8E7A5F`)
  - 70% – 84%: Pastel Aqua (`#A8D8DF`)
  - 85% – 99%: Coral Blush (`#E38382`)
  - 100%: Golden Cream (`#FFF9F2`)
- Setiap kali progres kebersihan mencapai milestone:
  - 70%: Bintang 1 aktif dan meletup (*Pop Scale 1.4x*).
  - 85%: Bintang 2 aktif dan meletup (*Pop Scale 1.4x*).
  - 100%: Bintang 3 aktif dan meletup (*Pop Scale 1.4x*) serta memicu efek partikel sparkle UI jika ada.
- Jika pemain me-reset ruangan (misal saat restart atau level load), nilai meteran dan status bintang kembali ke kondisi awal secara bersih tanpa error.

## Evidence

- Code/asset: `Assets/Script/UI/CleanlinessMeterUI.cs` saat ini masih berupa stub kosong `NewMonoBehaviourScript`.
- Technical design: `Assets/Docs/Pretelan Seluruh System Mekanik.md` §4.1.2 (`CleanlinessMeterUI`) `[P0 - CORE MVP]`.
- GDD/PLGDD: `Assets/Docs/GDD.md` §10.2 & §14; `Assets/Docs/Art Direction.md` §5 & §14.
- Current gap: Belum ada script UI yang menghubungkan event rasio kebersihan dari `CleaningSystemManager` ke komponen Slider dan badge bintang di Canvas.

## Scope

### In scope

- Refactor dan implementasi `CleanlinessMeterUI.cs` di namespace global / UI.
- Serialized field untuk referensi `Slider`, `Image` (fill bar), 3 transform/badge bintang (70%, 85%, 100%), optional text percentage (`TextMeshProUGUI`), dan optional sparkle effect.
- Integrasi event `CleaningSystemManager.Instance.OnCleanlinessRatioChanged`.
- Animasi nilai slider menggunakan DOTween (`DOValue`).
- Animasi perubahan warna fill bar menggunakan DOTween (`DOColor`).
- Animasi pop scale untuk badge milestone bintang menggunakan DOTween (`DOScale` / `DOPunchScale`).
- Cleanup tween aman (`DOTween.Kill`) pada `OnDisable` / `OnDestroy`.

### Out of scope

- Membuat atau mengubah prefab UI atau scene secara langsung (dilarang oleh Agentrule, dilakukan manual oleh developer).
- Mengubah logika perhitungan kebersihan di `CleaningSystemManager.cs`.
- Logika sound effect audio manager (disediakan event callback / hook SFX ringan).

## Technical approach

1. Script `CleanlinessMeterUI` mewarisi `MonoBehaviour`.
2. Pada `OnEnable`/`Start`, subscribe ke event `CleaningSystemManager.Instance.OnCleanlinessRatioChanged`. Bila instance sudah ada, langsung sinkronisasi nilai awal.
3. Pada `OnDisable`/`OnDestroy`, unsubscribe dari event dan hentikan semua active tween terkait (`_slider.DOKill()`, dll).
4. Saat `OnCleanlinessRatioChanged(float ratio)` terpanggil:
   - Jalankan `_slider.DOValue(ratio, _tweenDuration).SetEase(Ease.OutQuad)`.
   - Update warna fill bar ke palet sesuai range:
     - < 0.70f: `#8E7A5F`
     - < 0.85f: `#A8D8DF`
     - < 1.00f: `#E38382`
     - == 1.00f: `#FFF9F2`
   - Evaluasi milestone bintang: jika ratio melewati ambang dan bintang belum aktif, aktifkan visual bintang dan jalankan punch/pop scale.
   - Jika rasio turun kembali ke bawah threshold, reset status bintang.

## Files expected to change

- `Assets/Script/UI/CleanlinessMeterUI.cs`

## Interfaces and state

- Public API/type changes:
  - `CleanlinessMeterUI` menggantikan `NewMonoBehaviourScript`.
  - Method `SetRatio(float ratio01, bool instant = false)` untuk pengujian manual/eksternal.
  - Method `ResetMeter()` untuk inisialisasi ulang.
- Runtime state changes:
  - `_star1Unlocked`, `_star2Unlocked`, `_star3Unlocked` (boolean flags).
  - Nilai slider di Canvas.
- Save/load impact: Tidak ada.
- Scene/Inspector impact: Komponen dipasang di GameObject HUD CleanlinessMeter dengan slot Slider, Fill Image, Star 1/2/3 Badges dihubungkan via Inspector.
- Events and dependencies:
  - Bergantung pada `CleaningSystemManager` (`OnCleanlinessRatioChanged`).
  - Bergantung pada `DG.Tweening` (DOTween).

## Invariants

- Tidak mengubah `.unity`, `.prefab`, `.meta`.
- Mengikuti C# naming convention (`_camelCase` serialized, `PascalCase` methods).
- Header informasi fungsi di awal script.
- Bebas alokasi garbage collection berulang pada per-frame update.

## Risks

- `CleaningSystemManager.Instance` mungkin belum siap saat `Awake`/`Start` di scene tertentu: ditangani dengan null check dan lazy check saat event pertama atau `Start`.
- Tween conflict jika ratio berubah sangat cepat: ditangani dengan membunuh/menimpa tween sebelumnya menggunakan `DOValue().SetEase(...)`.

## Approval gate

- Required: Yes
- Reason: Implementasi fitur UI HUD Core MVP [P0].
- Approval: Approved by User, 2026-11-21

## Acceptance criteria

- [ ] Script `CleanlinessMeterUI.cs` memiliki header informasi dan class name yang sesuai dengan nama file.
- [ ] Tersedia SerializedField yang jelas untuk `Slider`, `Image` fill, 3 badge bintang, dan opsi teks TMPro.
- [ ] Berlangganan event `CleaningSystemManager.Instance.OnCleanlinessRatioChanged` dan berhenti berlangganan saat `OnDisable`/`OnDestroy`.
- [ ] Slider bergerak halus ke nilai target rasio (0.0 – 1.0) dengan DOTween.
- [ ] Warna fill bar berubah sesuai palet dokumen (Grime Brown -> Pastel Aqua -> Coral Blush -> Golden Cream).
- [ ] Bintang 1 (70%), Bintang 2 (85%), dan Bintang 3 (100%) memicu efek pop scale saat rasio melewati batas.
- [ ] Semua active tween dihentikan secara aman saat objek dinonaktifkan atau dihancurkan.
- [ ] Tidak ada compile error di script.
