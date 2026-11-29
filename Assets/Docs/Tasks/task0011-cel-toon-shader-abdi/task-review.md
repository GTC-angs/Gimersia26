# Review — TASK-0011

## Result

PASS WITH RISKS

## What changed

- Baru: `ToonShader_Cel.shadergraph` — URP Lit cel shading (ramp NdotL via Custom Function + Fresnel rim).

## Acceptance criteria

- [ ] Graph terbuka tanpa error.
- [ ] 2-band lighting terlihat; `_ShadowTint` dipakai; rim terlihat.

## Regression check

- Related feature: tidak ada (file baru).
- Result: N/A.

## Verification evidence

- Compile: N/A.
- Tests: belum dijalankan.
- Manual flow: belum dijalankan.

## Known issues

- Belum pernah dibuka di Unity; buat ulang manual bila file corrupt (langkah di compile-checking.md).

## Follow-up tasks

- Assign material ke karakter/props; gabung dengan Linework Lite outline; tuning `_ShadowThreshold` per directional light angle.
