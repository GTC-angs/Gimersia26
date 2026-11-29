# Review — Breakable Window (Dash Only)

## Result

PASS WITH RISKS

## What changed

- Script BreakableWindow dengan OnCollisionEnter → cek PlayerStaminaController.IsDashing.
- Saat pecah: window_solid dimatikan, window_break diaktifkan, semua Rigidbody serpihan isKinematic=false + AddForce/AddTorque.
- Komponen dipasang di 5 instance prefab framewindow_solid 1.

## Acceptance criteria

- [x] Compile & validasi struktur.
- [ ] Smoke test Editor.

## Regression check

- Result: perubahan aditif/terkonsentrasi; tidak ada API lama yang dihapus.

## Verification evidence

- Compile: 0 error.
- Manual: belum.

## Known issues

- Smoke test belum dijalankan di Editor.

## Follow-up tasks

- Sesuaikan tuning di Inspector setelah playtest.
