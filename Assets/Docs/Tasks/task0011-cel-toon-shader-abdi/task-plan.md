# TASK-0011 — Cel Shading Toon Shader (URP Lit)

## Goal

Shader cel-shading **asli** (bukan post-process): lighting NdotL di-step jadi ramp 2-band, shadow berwarna (bukan hitam), rim light emas — dipakai sebagai material permukaan objek.

## User behavior

- Material dengan shader ini menampilkan gradasi cahaya diskrit (lit/shadow), bukan gradient halus.
- Shadow tint bisa diatur (default Deep Plum `#4A4368` — palet The Romantic).
- Rim light emas (`#F2C14E`) muncul di tepi objek menghadap menjauh dari cahaya utama.

## Evidence

- Code/asset: `Assets/ShaderGraph/ToonShader_Cel.shadergraph` (BARU); `Assets/ShaderGraph/ToonShader_Fullscreen.shadergraph` (task0010 — post-process toon, BUKAN cel shading)
- Technical design: `Art Direction.md` (arah visual toon/cel, palet The Romantic), URP package `Samples~/ProductionReady/Lit/URPLit.shadergraph` (struktur URP Lit graph)
- GDD/PLGDD: GDD §8 (arah visual)
- Current gap: belum ada material cel shading; fullscreen toon hanya meniru tampilan di warna akhir tanpa lighting information.

## Scope

### In scope

- URP Lit shader graph: `BaseColor`, `ShadowTint`, `ShadowThreshold`, `Softness`, `Metallic`, `Smoothness`, `RimColor`, `RimPower`, `RimStrength`.
- Custom Function `ToonRamp` (inline HLSL): `GetMainLight(TransformWorldToShadowCoord(PositionWS))`, `NdotL × shadowAttenuation`, `smoothstep(threshold ± softness)`.
- `BaseColor × lerp(ShadowTint, white, Ramp)` → BaseColor block; rim (Fresnel × RimColor × RimStrength) → Emission block.

### Out of scope

- Outline (Linework Lite), toon untuk karakter spesifik, post-process (task0010), scene/prefab edits, material assignment (manual developer).

## Technical approach

Graph ditulis langsung (JSON) karena tidak ada otomasi editor Unity. Struktur URP Lit (Position/Normal vertex blocks + BaseColor/Metallic/Smoothness/NormalTS/Emission/Alpha fragment blocks) diikuti dari sample `URPLit.shadergraph`. Lighting NdotL tidak tersedia sebagai node bawaan → `CustomFunctionNode` (m_SourceType=String) dengan HLSL inline mengevaluasi main light + shadow attenuation, lalu di-step via `smoothstep`. Rim via `FresnelNode` (power = `_RimPower`).

## Files expected to change

- `Assets/ShaderGraph/ToonShader_Cel.shadergraph` (baru; `.meta` digenerate Unity)
- `Assets/Docs/Tasks/task0011-cel-toon-shader-abdi/*`

## Interfaces and state

- Public API/type changes: property `_BaseColor`, `_ShadowTint`, `_ShadowThreshold`, `_Softness`, `_Metallic`, `_Smoothness`, `_RimColor`, `_RimPower`, `_RimStrength` di material.
- Runtime state changes: none.
- Save/load impact: none.
- Scene/Inspector impact: perlu material baru + assign ke objek (manual).
- Events and dependencies: URP Lit shader path, main light + shadows aktif di scene.

## Invariants

- Tidak mengubah `.unity`/`.prefab`/`.meta`.
- File bersifat aditif; `ToonShader_Fullscreen` tidak disentuh.
- Tidak ada dependency eksternal (inline HLSL, tanpa `.hlsl` include).

## Risks

- Graph ditulis manual; jika Unity gagal import, buat ulang manual di Editor (lihat compile-checking.md) atau restore kosong lalu rebuild node per node.
- Performa: `GetMainLight(shadowCoord)` dapat menambah lookup; aman untuk URP forward+.
- Custom Function dengan inline HLSL mengharuskan URP menyertakan Lighting.hlsl — sudah default untuk target URP Lit.

## Approval gate

- Required: Yes
- Reason: aset shader baru yang dipakai produksi.
- Approval: Approved by User, 2026-11-19 (chat: minta toon shader asli).

## Acceptance criteria

- [ ] Graph terbuka tanpa error di Unity; node lengkap tampil.
- [ ] Material dari shader ini menampilkan 2 band lighting (lit/shadow) dengan batas sesuai `_ShadowThreshold`.
- [ ] Shadow tidak hitam murni — memakai `_ShadowTint`.
- [ ] Rim light muncul di tepi objek, kekuatannya diatur `_RimStrength`.
- [ ] Berjalan 60 FPS di scene target.
