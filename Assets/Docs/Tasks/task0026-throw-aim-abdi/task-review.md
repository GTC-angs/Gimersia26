# Review — Throw Aim Visual

## Result

PASS WITH RISKS

## What changed

- LineRenderer di-author di player (bukan runtime), warna aqua, material M_AimLine.
- PlayerThrowController._line di-assign di scene; DrawPreview sudah menghitung gravitasi + Linecast ke obstacle.
- Aim hanya tampil saat charge aktif & item tidak Heavy.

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
