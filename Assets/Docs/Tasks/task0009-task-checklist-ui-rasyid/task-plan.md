# TASK-0009 — Implementasi TaskCheckListUI (Daftar Tugas & Strikethrough Status)

## Goal

Mengimplementasikan `TaskCheckListUI.cs` pada HUD untuk menampilkan daftar baris tugas ruangan dengan status checkbox, teks yang dicoret (strikethrough) dan memudar saat tugas selesai, serta hook audio cue keberhasilan.

## User behavior

- Pemain dapat melihat daftar tugas ruangan di sudut kiri atas layar.
- Tugas yang belum selesai memiliki status checkbox kosong/inaktif dan teks terbaca jelas.
- Tugas yang telah selesai berubah menjadi checkbox tercentang `[✔]`, teks tercoret `<s>`, dan memudar halus.
- Terdapat hook efek audio saat tugas tuntas.

## Evidence

- Code/asset: `Assets/Resources/Scripts/UI/TaskCheckListUI.cs` sebelumnya hanya stub kosong.
- Technical design: `Assets/Docs/Pretelan Seluruh System Mekanik.md` §4.1.3 `[P0 - CORE MVP]`.

## Scope

### In scope

- Struktur data `TaskRow` (Gameobject root, text TMPro, icon check, sprite checked & unchecked).
- Serialized list `TaskRow` untuk diisi slot baris tugas via Unity Inspector.
- Method `UpdateTask(int index, string taskText, bool isDone)` dan `SetTaskDone(int index, bool isDone)`.
- Method `ClearAllTasks()` untuk reset.
- Dukungan audio cue opsional (`AudioClip _taskCompleteSound`).

### Out of scope

- Mengubah scene atau prefab.
- Backend pengelola misi ruangan (RoomTaskManager) yang belum dibuat.

## Technical approach

Menerapkan pendekatan modular dan KISS. Menggunakan class serializable `TaskRow` sehingga designer dapat memasang 3-5 baris tugas di Canvas Inspector secara fleksibel tanpa memerlukan prefab instantiator kompleks di runtime.

## Files expected to change

- `Assets/Resources/Scripts/UI/TaskCheckListUI.cs`

## Approval gate

- Required: Yes
- Approval: Approved by User, 2026-11-28.

## Acceptance criteria

- [ ] Header informasi di baris pertama script.
- [ ] Tersedia class serializable `TaskRow` dengan komponen teks dan icon.
- [ ] Mendukung pembaruan teks dan status selesai dengan strikethrough.
- [ ] Tersedia audio feedback hook saat tugas tuntas.
- [ ] Bebas compile error.
