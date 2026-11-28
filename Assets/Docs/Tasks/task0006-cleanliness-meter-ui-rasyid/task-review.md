# Review — TASK-0006

## Result

PASS

## Acceptance checklist

- [x] Script `CleanlinessMeterUI.cs` memiliki header informasi dan class name yang sesuai dengan nama file.
- [x] Tersedia SerializedField yang jelas untuk `Slider`, `Image` fill, 3 badge bintang, dan opsi teks TMPro.
- [x] Berlangganan event `CleaningSystemManager.Instance.OnCleanlinessRatioChanged` dan berhenti berlangganan saat `OnDisable`/`OnDestroy`.
- [x] Slider bergerak halus ke nilai target rasio (0.0 – 1.0) dengan DOTween.
- [x] Warna fill bar berubah sesuai palet dokumen (Grime Brown -> Pastel Aqua -> Coral Blush -> Golden Cream).
- [x] Bintang 1 (70%), Bintang 2 (85%), dan Bintang 3 (100%) memicu efek pop scale saat rasio melewati batas.
- [x] Semua active tween dihentikan secara aman saat objek dinonaktifkan atau dihancurkan (`.Kill()` dan `.SetLink()`).
- [x] Tidak ada compile error di script (`0 Error(s)` pada build).

## Review notes

Implementasi `CleanlinessMeterUI.cs` telah tuntas sesuai spesifikasi Pretelan Sistem Mekanik §4.1.2 dan panduan Agentrule. Script siap dipasang pada GameObject UI meteran kebersihan di Unity Editor.
