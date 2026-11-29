# Review — Performance Saving Setup

## Result

PASS WITH RISKS

## What changed

- PC_RPAsset: shadowmap 2048→1024, shadow distance 50→35, cascade 4→2, additional lights 4→2, additional shadows/cookies off.
- PC_Renderer: SSAO renderer feature dinonaktifkan.
- PerformanceBootstrap di Managers: targetFrameRate 60, vSync 0, sleepTimeout NeverSleep, allowOcclusionWhenDynamic=true.
- OcclusionCullingSettings: smallestOccluder 5→2, smallestHole 0.25→0.15 (perlu bake manual di Editor).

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
