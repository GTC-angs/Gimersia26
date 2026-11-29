# TASK — Breakable Window (Dash Only)

## Goal

5 window di scene bisa dipecah dengan air dash, serpihan menyebar.

## User behavior

Kaca hanya pecah saat player air dash; serpihanWindow_break aktif & terpental keluar.

## Evidence

- Scene: window_solid (kaca utuh)
- window_break (parent serpihan
- awalnya nonaktif)
- Pretelan §1.2 Dash

## Scope

### In scope

- Script BreakableWindow dengan OnCollisionEnter → cek PlayerStaminaController.IsDashing.
- Saat pecah: window_solid dimatikan, window_break diaktifkan, semua Rigidbody serpihan isKinematic=false + AddForce/AddTorque.
- Komponen dipasang di 5 instance prefab framewindow_solid 1.

### Out of scope

Perubahan di luar file yang tercantum; scene/prefab selain `testing_placement_lvl1_agent`.

## Files expected to change

- `Assets/Resources/Scripts/System/BreakableWindow.cs`
- `Assets/Scenes/testing_placement_lvl1_agent.unity`

## Interfaces and state

- Public API/type changes: sesuai perubahan script pada task ini.
- Runtime state changes: status tool/wheel/kaca/aim/performance.
- Save/load impact: none.
- Scene/Inspector impact: komponen & referensi baru di scene `_agent`.

## Invariants

- Hanya scene `_agent` & aset yang disebut yang diubah; `.meta` existing tidak disentuh.
- Strictly NO AI-generated assets.
- Compile bersih, YAML valid, `SceneRoots` tetap blok terakhir.

## Risks

- Serpihan memakai MeshCollider bawaan prefab; performa masih aman (20 cell per jendela).
- Bila dash tidak terdeteksi, cek PlayerStaminaController.IsDashing.

## Approval gate

- Required: Yes
- Reason: diminta eksplisit user.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Player biasa menabrak kaca → tidak pecah.
- [ ] Player air dash menabrak kaca → pecah & serpihan terpental.
