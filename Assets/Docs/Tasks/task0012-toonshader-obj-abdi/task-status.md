# Status — TASK-0012

## Current phase

Verification (Implementation selesai; menunggu import & test di Unity Editor)

## Completed

- [x] Exploration: template kosong (Sprite Unlit), pola custom function File mode, `ToonShader_Cel.shadergraph` (task0011)
- [x] Planning: `task-plan.md`
- [x] Approval: Approved by User, 2026-11-19
- [x] Implementation: `ToonRamp.hlsl`, patch subtarget SpriteUnlit → Unlit, isi graph (Position/Normal → ToonRamp → Lerp/Multiply/Fresnel/Add → BaseColor)
- [x] Revisi: `BaseColor` property diganti input texture `_BaseMap` + `Sample Texture 2D` (UV0); tex × shade → Add rim → BaseColor
- [x] Fix error `undeclared identifier 'ToonRamp_float'`: `ToonRamp.hlsl` mendefinisikan `ToonRamp_float`/`_half` (nama persis panggilan SG)

## In progress

- [ ] Import graph di Unity — cek Console
- [ ] Buat material + assign ke objek test

## Blockers

None known.

## Changed files

- `Assets/ShaderGraph/ToonShader_Obj.shadergraph` (mungkin perlu regenerate `.meta`? Tidak — meta lama dipertahankan)
- `Assets/ShaderGraph/ToonRamp.hlsl` (baru, GUID `1bb4674b46d743c7be3b4abc382f0656`)
- `Assets/ShaderGraph/ToonRamp.hlsl.meta` (baru)

## Verification evidence

- Compile: N/A (JSON SG + HLSL); referensi node/slot/edge divalidasi script — semua resolve.
- Tests: belum dijalankan.
- Smoke test: belum dijalankan.
- Inspector/scene check: menunggu developer.

## Decisions and deviations

- Subtarget diganti Sprite Unlit → Unlit 3D (template salah untuk objek 3D); dicatat di plan.
- Rim di-add ke BaseColor (Unlit tidak punya Emission block).
- Lighting manual via `ToonRamp.hlsl` (Unlit tidak include Lighting.hlsl).
- Backup graph lama: `Temp/opencode/ToonShader_Obj.shadergraph.bak`.
