# Status — TASK-0011

## Current phase

Verification (Implementation selesai; menunggu import & test di Unity Editor)

## Completed

- [x] Exploration: URPLit sample, Fresnel/Position/Normal/CustomFunction node internals
- [x] Planning: `task-plan.md`
- [x] Approval: Approved by User, 2026-11-19
- [x] Implementation: graph URP Lit cel shading — `ToonShader_Cel.shadergraph` (75 dokumen; struktur tervalidasi script)

## In progress

- [ ] Import graph di Unity (cek Console)
- [ ] Buat material, assign ke objek, bandingkan lit/shadow

## Blockers

None known. Risiko utama: graph ditulis manual.

## Changed files

- `Assets/ShaderGraph/ToonShader_Cel.shadergraph` (baru)

## Verification evidence

- Compile: N/A (JSON SG); referensi node/slot/edge divalidasi via script — semua resolve.
- Tests: belum dijalankan.
- Smoke test: belum dijalankan.
- Inspector/scene check: menunggu developer.

## Decisions and deviations

- ToonShader_Fullscreen (task0010) tidak dihapus; perannya post-process grading, bukan cel shading.
- Shadow memakai `smoothstep(NdotL, threshold±softness)` × `shadowAttenuation`.
- Rim = Fresnel × `_RimColor` × `_RimStrength` → Emission.
