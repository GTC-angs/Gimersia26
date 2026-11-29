# Compile Checking & Manual Test — TASK-0017

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka; backup: `Temp/opencode/testing_placement_lvl1_agent.before-radial.unity`.
- Console terbuka.

## Langkah tes

1. Play. Tekan `Space` (P1) → lompat; di udara tekan `Space` lagi → air dash. P2 pakai `Numpad0`. Gamepad South untuk keduanya.
2. P1 tahan `Q`: wheel Emote muncul dekat kepala, 4 irisan (Tos/Peluk/Semangat/Iseng). Tekan `A`/`D` → highlight bergeser. Lepas `Q` → emote jalan & mood naik.
3. P2 tahan `Numpad .`, pilih dengan `Numpad1/2`, lepas.
4. P1 tahan `R`: wheel Tool (Sapu/Tangan/Kemoceng/Pel). Pilih `Pel`, lepas → `PlayerCleaner._currentTool` jadi Mop; `E` tidak lagi mengangkat barang.
5. Pastikan wheel menghadap kamera & tidak ikut berputar saat player jalan.

## Output yang diharapkan

- Jump/dash satu tombol; wheel muncul & responsif; tool berubah sesuai pilihan.

## Jika gagal

- **Jump masih Q:** cek override `PlayerMovementController._keyJump` P1 = 1 di Inspector.
- **Wheel tidak muncul:** cek komponen `RadialMenuUI` aktif, mode 0=Emote/1=Tool, dan controller (Emote/Tool) ada di player yang sama.
- **Wheel salah arah:** `Camera.main` harus ada; cek billboard di `LateUpdate`.
- **Tool tidak berubah:** cek `PlayerToolSwitcher.CurrentTool` & `PlayerCleaner.SetTool` dipanggil saat lepas tombol.
- **Scene error:** restore backup.
