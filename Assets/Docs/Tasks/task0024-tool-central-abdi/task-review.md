# Review — Centralized Tool Semantics

## Result

PASS WITH RISKS

## What changed

- PlayerToolSwitcher: CanGrab, CanThrow, CanClean(GrimeLevel), ToolName.
- Saat wheel Tool dilepas → CurrentTool berubah & langsung diteruskan ke PlayerCleaner.SetTool.
- PlayerCleaner.CleanStep menolak noda yang tidak cocok dengan tool aktif.
- PlayerThrowController hanya mengisi charge saat tool = Hand.
- PlayerInteractionController hanya mengangkat saat tool = Hand.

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
