# TASK-0022 — Penyempurnaan UIManager (Menu Flow & Panel Navigation)

## Goal

Menyempurnakan `UIManager.cs` dengan pendekatan seminimal mungkin (KISS) agar metode button callback menjadi `public` (dapat dipanggil oleh Unity UI Button `OnClick`), mendukung transisi panel pop-up (Option, Credit, Exit, SelectLevel) dengan penutupan via tombol Cancel/Escape, serta penanganan scene load yang andal tanpa overengineering.

## User behavior

- Tombol `PLAY`, `OPTION`, `CREDITS`, dan `EXIT` di Main Menu dapat memicu aksi atau membuka panel masing-masing.
- Menekan tombol `Escape` pada keyboard atau tombol `Cancel (East/B)` pada Gamepad akan menutup panel yang sedang aktif dan kembali ke kondisi `Neutral`.
- Pemain dapat memilih level atau melanjutkan ke level berikutnya secara konsisten.
- Tombol konfirmasi keluar akan menutup aplikasi game (`Application.Quit`).

## Evidence

- Code/asset: `Assets/Resources/Scripts/UI/UIManager.cs` sebelumnya memiliki method-method callback berstatus private/package-private sehingga tidak bisa di-hook oleh Button `OnClick` di Inspector.
- Technical design: `Assets/Docs/Pretelan Seluruh System Mekanik.md` §4.4.1 `[P0 - CORE MVP]`.

## Scope

### In scope

- Mempertahankan seluruh field serialized yang sudah ada (`optionPanel`, `creditPanel`, `exitPanel`, `selectLevelPanel`, `LevelID`).
- Menambahkan slot opsional `firstSelectedButton` untuk inisialisasi fokus gamepad.
- Mengubah seluruh method aksi menjadi `public` (`Play`, `Option`, `Credit`, `Exit`, `ConfirmExit`, `CloseAllPanels`, `PlayLevelOne`, `PlayLevelTwo`, `PlayLevelThree`, `NextLevel`, `MainMenu`).
- Menangani input penutupan panel via `Keyboard.current.escapeKey` dan `Gamepad.current.buttonEast` secara aman.
- Menerapkan prinsip KISS dan zero overengineering.

### Out of scope

- Mengubah file scene `.unity` atau prefab langsung (dilarang oleh Agentrule, dilakukan manual oleh developer).
- Menambah sistem scene loader asynchronous/addressables yang kompleks.

## Technical approach

Mengoptimalkan script `UIManager.cs` yang sudah ada dengan membuat callback method menjadi `public`, menambahkan method `Credit()` dan `ConfirmExit()`, serta menyempurnakan pengecekan `UIState` saat tombol cancel ditekan.

## Files expected to change

- `Assets/Resources/Scripts/UI/UIManager.cs`

## Approval gate

- Required: Yes
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Header informasi di baris pertama script.
- [ ] Seluruh fungsi tombol berstatus `public` dan dapat dipanggil oleh Button `OnClick`.
- [ ] Panel pop-up (Option, Credit, Exit, SelectLevel) dapat dibuka dan ditutup dengan tombol Escape/Cancel.
- [ ] Mempertahankan struktur awal developer tanpa overengineering.
- [ ] Bebas compile error (`0 Error`).
