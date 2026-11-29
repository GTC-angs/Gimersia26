# TASK-0012 — ToonShader_Obj (Unlit Toon, 3D)

## Goal

Mengisi shader graph `ToonShader_Obj.shadergraph` yang masih kosong menjadi toon shader 3D bergaya cel shading di atas target URP Unlit — dengan ramp lighting 2-band, shadow tint, dan rim light.

## User behavior

- Objek memakai material ini menampilkan 2 band lighting (lit/shadow) + rim light di tepi.
- Shadow berwarna plum, bukan hitam.
- Rim emas di silhouette, diatur `_RimPower`/`_RimStrength`.
- Unlit: tidak ada biaya lighting URP standar; lighting dievaluasi manual via custom function.

## Evidence

- Code/asset: `Assets/ShaderGraph/ToonShader_Obj.shadergraph` (template Sprite Unlit kosong), `Assets/ShaderGraph/ToonRamp.hlsl` (baru)
- Technical design: `Art Direction.md` (palet The Romantic), `ToonShader_Cel.shadergraph` (task0011 — versi Lit)
- GDD/PLGDD: GDD §8
- Current gap: graph kosong (2 block vertex Position/Normal/Tangent + BaseColor/Alpha), subtarget salah (Sprite Unlit, untuk sprite 2D).

## Update

- Input warna berasal dari texture property `_BaseMap` (Sample Texture 2D, UV0), bukan `_BaseColor` warna polos.
- Fix custom function: HLSL harus mendefinisikan `ToonRamp_float`/`ToonRamp_half` (bukan `ToonRamp`) karena Shader Graph memanggil `<name>_$precision`.

## Scope

### In scope

- Patch subtarget `UniversalSpriteUnlitSubTarget` → `UniversalUnlitSubTarget` (template 3D).
- Custom Function `ToonRamp` (File mode, `ToonRamp.hlsl`): `GetMainLight(shadowCoord)` → `NdotL × shadowAttenuation` → `smoothstep(threshold ± softness)`.
- Graph: `Position(World)`, `Normal Vector(World)` → ToonRamp → `Lerp(ShadowTint, white)` → `BaseColor × Shade` → `+ Fresnel rim × RimColor × RimStrength` → BaseColor block.
- Properties: `_BaseColor`, `_ShadowTint`, `_ShadowThreshold`, `_Softness`, `_RimColor`, `_RimPower`, `_RimStrength`.

### Out of scope

- Lit versi (task0011), outline Linework Lite, perubahan scene/prefab, material assignment (manual developer).

## Technical approach

Template Sprite Unlit salah untuk objek 3D → subtarget diganti ke Unlit 3D. Karena Unlit tidak menyertakan `Lighting.hlsl`, ramp lighting dipindah ke `ToonRamp.hlsl` (File mode custom function, include path registered via `functionSourceUsePragmas`). Preview-safe: body fungsi di-guard `#if SHADERGRAPH_PREVIEW` (return 1.0). Rim = Fresnel × `_RimColor` × `_RimStrength`, ditambahkan ke warna akhir (unlit tidak punya Emission block).

## Files expected to change

- `Assets/ShaderGraph/ToonShader_Obj.shadergraph`
- `Assets/ShaderGraph/ToonRamp.hlsl` + `ToonRamp.hlsl.meta` (baru)
- `Assets/Docs/Tasks/task0012-toonshader-obj-abdi/*`

## Interfaces and state

- Public API/type changes: property `_BaseColor`, `_ShadowTint`, `_ShadowThreshold`, `_Softness`, `_RimColor`, `_RimPower`, `_RimStrength`.
- Runtime state changes: none.
- Save/load impact: none.
- Scene/Inspector impact: buat material + assign (manual).
- Events and dependencies: `ToonRamp.hlsl` di-include oleh shader generated (pragma include).

## Invariants

- `.meta` `ToonShader_Obj.shadergraph` tidak diubah (GUID material stabil); `.meta` `ToonRamp.hlsl` baru digenerate.
- Tidak mengubah scene/prefab.
- Preview graph tidak error (guard `SHADERGRAPH_PREVIEW`).

## Risks

- Graph ditulis manual; verifikasi di Unity wajib (lihat compile-checking.md).
- `.hlsl` GUID tidak cocok → custom function gagal; md5 GUID tercatat di task-status.
- Shadow attenuation butuh main light shadow aktif di scene/quality settings.

## Approval gate

- Required: Yes
- Reason: aset shader yang akan dipakai produksi.
- Approval: Approved by User, 2026-11-19 (chat: "tolong jadiin itu toon shader").

## Acceptance criteria

- [ ] Graph terbuka tanpa error; semua node tampil.
- [ ] 2-band lighting terlihat; shadow memakai `_ShadowTint`.
- [ ] Rim light terlihat di tepi.
- [ ] Preview graph jalan (tidak merah).
- [ ] Build/play di scene test tidak error.
