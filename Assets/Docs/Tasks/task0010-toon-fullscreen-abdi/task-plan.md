# TASK-0010 — Toon Fullscreen Shader Graph (URP)

## Goal

Mengisi `Assets/ShaderGraph/ToonShader_Fullscreen.shadergraph` dengan node graph efek fullscreen "Toon" (posterize + lerp intensity) dan mendokumentasikan cara pasangnya sebagai Full Screen Pass pada URP Renderer.

## User behavior

- Shader menghasilkan gambar fullscreen bergaya cel/toon (warna diposterize ke `Steps` level).
- Kekuatan efek diatur lewat `Intensity` (0 = original, 1 = full posterize).

## Evidence

- Code/asset: `Assets/ShaderGraph/ToonShader_Fullscreen.shadergraph` (sebelumnya template kosong berisi 2 BlockNode)
- Technical design: `Art Direction.md` (gaya visual toon/cel), URP package sample `FullscreenInvertColors.shadergraph` (pola node `UniversalSampleBufferNode` BufferType=BlitSource)
- GDD/PLGDD: GDD §8 (arah visual)
- Current gap: graph kosong — belum ada node sama sekali.

## Scope

### In scope

- Isi graph: URP Sample Buffer (BlitSource) → Posterize → Lerp(Intensity) → BaseColor.
- Property `_Steps` (Range 2–16, default 4) dan `_Intensity` (Range 0–1, default 1).
- Dokumentasi wiring manual (compile-checking.md).

### Out of scope

- Renderer Feature, material, dan perubahan renderer asset/scene (manual developer).
- Efek toon lanjutan (outline depth-based, ramp texture, saturation) — Tier berikutnya.

## Technical approach

Graph dibangun langsung di format `.shadergraph` (JSON) mengikuti pola `FullscreenInvertColors.shadergraph` bawaan URP: `UniversalSampleBufferNode` (BufferType 2 = BlitSource) sebagai input warna layar, `PosterizeNode` (`floor(In/(1/Steps))*(1/Steps)`) untuk cel shading, `LerpNode` mencampur original vs posterized berdasarkan `_Intensity`. Alpha dibiarkan default 1 (tidak di-hook, sama seperti sample URP). UUID baru digenerate untuk semua node/property; id target (`UniversalFullscreenSubTarget`, `FullscreenData`) dipertahankan.

## Files expected to change

- `Assets/ShaderGraph/ToonShader_Fullscreen.shadergraph`
- `Assets/Docs/Tasks/task0010-toon-fullscreen-abdi/*`

## Interfaces and state

- Public API/type changes: property `_Steps`, `_Intensity` di material.
- Runtime state changes: none (post-process pasif).
- Save/load impact: none.
- Scene/Inspector impact: perlu material + Full Screen Pass Renderer Feature (manual).
- Events and dependencies: URP Full Screen Pass Renderer Feature.

## Invariants

- `.meta` shadergraph tidak diubah (GUID material tetap valid).
- Graph tetap bertipe Fullscreen (`UniversalFullscreenSubTarget`).
- Tidak menyentuh scene/prefab.

## Risks

- Graph ditulis manual (bukan lewat editor); bila Unity gagal membuka/mengimpor, restore dari backup dan buat ulang manual di editor mengikuti compile-checking.md.
- Efek hanya bekerja bila feature terpasang; tanpa wiring, layar tidak berubah.

## Approval gate

- Required: Yes
- Reason: menyentuh aset shader inti.
- Approval: Approved by User, 2026-11-19 (chat: "tolong bantu bikinin shader graph nya").

## Acceptance criteria

- [ ] Unity membuka graph tanpa error; nodes tampil (Sample Buffer → Posterize → Lerp → BaseColor).
- [ ] Material dari shader ini bisa dipasang ke Full Screen Pass Renderer Feature.
- [ ] Layar terlihat cel/toon dengan `_Steps` 4, `_Intensity` 1.
- [ ] `_Intensity` 0 = gambar original tanpa perubahan.

## Update 2026-11-19 (revisi)

Graph diperkuat dari sekadar posterize menjadi full toon post-process:
`Sample Buffer → Saturation (_Saturation, 0–3, default 1.25) → Posterize (_Steps) → Contrast (_Contrast, 0.5–2, default 1.1) → Lerp(_Intensity) → Base Color`.
