# Review — TASK-0012

## Result

PASS WITH RISKS

## What changed

- `ToonShader_Obj.shadergraph`: Sprite Unlit kosong → URP Unlit 3D toon (ramp NdotL, shadow tint, rim).
- `ToonRamp.hlsl`: custom function (preview-safe via `SHADERGRAPH_PREVIEW`).

## Acceptance criteria

- [ ] Graph terbuka tanpa error; 2-band lighting; rim terlihat.

## Regression check

- Related feature: tidak ada (graph kosong).
- Result: N/A.

## Verification evidence

- Compile: N/A.
- Tests: belum dijalankan.
- Manual flow: belum dijalankan.

## Known issues

- Belum di-import di Unity.

## Follow-up tasks

- task0011 (Lit cel) sebagai alternatif; kalau retroaktif, pilih salah satu jalur.
