# Compile Checking & Manual Test — TASK-0013 (Scene Agent)

## Goal

Panduan verifikasi scene `testing_placement_lvl1_agent` di Unity Editor.

## Prasyarat

- Unity 6000.1.7f1; backupscene: `C:/Users/ASUS/AppData/Local/Temp/opencode/testing_placement_lvl1_agent.before-scene-patch.unity`.
- Play dengan P1 (WASD + E) / P2 (Arrow + Numpad1).
- `DropZoneManager` & `CleaningSystemManager` masih ada di scene.

## Langkah tes

1. Buka scene, cek Hierarchy: `Objects > MovableObjects_Agent` berisi ±82 objek; `DropPoints_Agent` berisi 9 marker (8 baru + TV Tabung_Drop_point).
2. Play. Dekati Box Kecil / Meja / Radio / Tong Sampah / Ember yang berserakan.
3. Tekan grab (E / Numpad1): objek harus terangkat (sebelumnya hanya TV yang bisa).
4. Bawa ke marker drop point pasangannya, lepas:
   - harus snap halus (DOTween) ke posisi marker,
   - lalu terkunci (tidak bisa diangkat lagi).
5. Cek layer objek = 7 dan Rigidbody tidak kinematic saat bisa diangkat.
6. Cek Console: tidak ada error `DropZoneManager`/`PlayerCarryController`.

## Output yang diharapkan

- Semua objek di `MovableObjects_Agent` bisa di-grab (kecuali marker & furnitur yang sudah terkunci).
- 8 barang bisa dikembalikan ke drop point masing-masing.
- Tidak ada error.

## Jika gagal

- **Objek tetap tidak bisa diangkat:** cek Layer = 7; `PlayerInteractionController._itemMask` = 128; Rigidbody ada & `IsKinematic = false`.
- **Error duplicate Rigidbody di Console:** ada prefab dengan Rigidbody + override scene; hapus salah satu di Inspector (patch sudah mencoba menghindari ini).
- **Snap tidak jalan:** cek `DropZoneManager` aktif, `_snapPoint` tidak null, jarak < 0.5 m & sudut < 35°.
- **Objek melayang/jatuh terus:** sesuaikan `BoxCollider.m_Size` (default 1×1×1).
- **Posisiawnya berubah total:** pastikan transform `MovableObjects_Agent` di (0,0,0), rotasi 0, scale 1.
- **Scene corrupt:** restore dari backup di atas, lalu minta patch ulang.
