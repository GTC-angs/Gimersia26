# TASK-0013 — Placement Scene Agent Setup

## Goal

Scene `Assets/Scenes/testing_placement_lvl1_agent.unity` siap dipakai: semua objek di hierarchy Objects dapat di-grab/di-place, 8 barang dibuat berserakan, drop-zone/drop-point tersedia, dan ada hierarchy khusus barang movable.

## User behavior

- Pemain bisa mendekati dan mengangkat hampir semua objek (sebelumnya hanya TV Tabung).
- 8 barang awalnya rapi kini berserakan di ruangan.
- Tiap barang punya drop-zone ideal (marker mint) hasil snap.
- Hierarchy `MovableObjects_Agent` memuat semua barang yang bisa dipindahkan; `DropPoints_Agent` memuat marker.

## Evidence

- Code/asset: `Assets/Scenes/testing_placement_lvl1_agent.unity` (diubah — diizinkan khusus file `_agent`)
- Technical design: `PlayerInteractionController.cs` (`_itemMask = 128` = layer 7, `OverlapSphere`, butuh `attachedRigidbody` non-kinematic), `PlayerCarryController.cs`, `DropZone.cs`, `DropZoneManager.cs`, `Pretelan Seluruh System Mekanik.md` §1.3/§2.2
- Current gap: TV Tabung (layer 7 + Rigidbody + DropZone) saja yang bisa; objek lain layer 0 / tanpa Rigidbody / tanpa DropZone.

## Scope (3 dari 4 permintaan — sesi ini)

1. Sebarkan 8 barang: Box Kecil (2), Box Kecil (3), Box Kecil (4), Box Kecil, Meja, Radio, Tong Sampah, Ember.
2. Tambah komponen & objek pendukung angkat/place: layer 7 + Rigidbody/BoxCollider untuk 82 objek; 8 DropZone + 8 prefab `TV_Drop_point` sebagai marker.
3. Hierarchy baru: `MovableObjects_Agent` (anak Objects) + `DropPoints_Agent` (anak MovableObjects_Agent).

Out of scope (dikerjakan di chat berikutnya): menyambung semua mekanik di folder Tasks (SYS-05/06/07/08, mood, UI, cleaning, dll.) ke scene ini.

## Technical approach

Scene YAML dipatch langsung (diizinkan hanya untuk file `_agent`):
- Semua instance prefab di bawah `Objects` di-reparent ke `MovableObjects_Agent` (transform lokal 0 → posisi dunia不变).
- Override `m_Layer = 7` pada root GameObject tiap instance (mask player = 128 / layer 7).
- Tambah `Rigidbody` + `BoxCollider` lewat `m_AddedComponents` bila prefab belum memilikinya; duplikat dihapus dengan memeriksa komponen di prefab sumber.
- 8 barang dipindah ke posisi/rotasi baru; posisi lamanya dipakai sebagai titik `DropPoint`.
- Drop point = instance prefab `TV_Drop_point` (visual marker mint) + komponen `DropZone` pada barang dengan `_snapPoint` = transform drop point, radius 0.5 m, sudut 35°.

## Files expected to change

- `Assets/Scenes/testing_placement_lvl1_agent.unity`
- `Assets/Docs/Tasks/task0013-placement-scene-agent-abdi/*`

## Interfaces and state

- Public API/type changes: none (scene only).
- Runtime state changes: posisi/rotasi 8 objek, layer, komponen fisik, DropZone.
- Save/load impact: none.
- Scene/Inspector impact: hierarchy baru; wiring selesai di scene (tidak ada perubahan prefab/.meta).

## Invariants

- Hanya file scene `_agent` yang diubah; `.unity` lain, `.prefab`, `.meta` tidak disentuh.
- Tidak ada duplikat Rigidbody/Collider pada satu objek.
- Semua referensi fileID unik dan resolvable.

## Risks

- BoxCollider generik (1×1×1) mungkin belum pas per objek → tuning manual di Inspector.
- Objek dengan collider pada child tetap bisa di-grab karena `attachedRigidbody` menunjuk root.
- Posisi world berubah bila developer mengubah transform `MovableObjects_Agent` (biarkan di 0,0,0).

## Approval gate

- Required: Yes
- Reason: perubahan scene langsung, diizinkan user secara eksplisit untuk file `_agent`.
- Approval: Approved by User, 2026-11-29 (chat: "sekarang boleh kok mengubah scene ... nama filenya testing_placement_lvl1_agent").

## Acceptance criteria

- [x] 82 objek movable ber-layer 7 & punya Rigidbody/Collider (atau sudah dari prefab).
- [x] 8 barang berserakan (posisi/rotasi tervalidasi).
- [x] 8 DropZone + 8 drop point baru; TV drop point lama tetap ada.
- [x] Hierarchy `MovableObjects_Agent` + `DropPoints_Agent` ada.
- [ ] Smoke test di Unity Editor: grab & drop ke drop-zone berhasil.
