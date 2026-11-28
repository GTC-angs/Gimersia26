# TASK-0008 — Implementasi PlayerStatusUI (Avatar Portrait & Stamina Gauge)

## Goal

Mengimplementasikan `PlayerStatusUI.cs` untuk menampilkan potret karakter, label peran, dan status stamina pemain yang tersambung langsung ke `PlayerStaminaController.cs`, dengan pembedaan warna P1 Suami (Coral `#E38382`) dan P2 Istri (Aqua `#A8D8DF`), serta peringatan stamina habis (Critical Red `#C94F4F`).

## User behavior

- Pemain dapat memantau bar stamina karakter masing-masing secara realtime di HUD.
- Slot P1 (Suami) beraksen Coral Blush (`#E38382`).
- Slot P2 (Istri) beraksen Pastel Aqua (`#A8D8DF`).
- Ketika stamina berada di bawah batas dash/lelah, bar stamina berubah menjadi Critical Red (`#C94F4F`).

## Evidence

- Code/asset: `Assets/Resources/Scripts/UI/PlayerStatusUI.cs` sebelumnya berupa stub kosong bernama `PlayerUIStatus`.
- Technical design: `Assets/Docs/Pretelan Seluruh System Mekanik.md` §4.1.4 `[P0 - CORE MVP]`.
- Existing component: `Assets/Script/CCC/PlayerStaminaController.cs`.

## Scope

### In scope

- Sinkronisasi nama class menjadi `PlayerStatusUI`.
- Serialized field untuk `Image _portraitImage`, `TextMeshProUGUI _nameText`, `Slider _staminaSlider`, `Image _staminaFillImage`.
- Referensi ke `PlayerStaminaController`.
- Palet warna role (P1 Coral, P2 Aqua, Exhausted Red).
- Pengaturan via Inspector maupun via API `SetTargetController(controller, role)`.

### Out of scope

- Mengubah scene atau prefab.
- World-space ring di bawah kaki (akan dibuat modular saat visual aset siap).

## Technical approach

Script membaca nilai `Stamina` dari `PlayerStaminaController` yang sudah ada, mengupdate nilai `_staminaSlider`, serta mengganti warna fill image jika stamina berada di bawah ambang batas (KISS).

## Files expected to change

- `Assets/Resources/Scripts/UI/PlayerStatusUI.cs`

## Approval gate

- Required: Yes
- Approval: Approved by User, 2026-11-28.

## Acceptance criteria

- [ ] Nama class sesuai nama file `PlayerStatusUI`.
- [ ] Tersedia SerializedField untuk portrait, nama, slider, dan fill image.
- [ ] Terintegrasi membaca stamina dari `PlayerStaminaController`.
- [ ] Warna fill menyesuaikan peran (P1 Coral, P2 Aqua) dan berubah merah saat stamina rendah.
- [ ] Tidak ada compile error.
